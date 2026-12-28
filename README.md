# Titan Fitness API

The .NET 10 web host serves the Angular staff portal. Run the following from the solution directory using PowerShell. The API supports Neon PostgreSQL and local SQL Server.

## Neon PostgreSQL

From the linked solution root, check the selected Neon branch before deploying or migrating. The production branch contains live data. Use a development branch for isolated changes.

```powershell
npm ci
neon deploy
npm run build
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet ef database update --context NeonDbContext --project TitanFitnessApi.Repos --startup-project TitanFitnessApi
npm start
```

The API reads the pooled DATABASE_URL at runtime and EF uses DATABASE_URL_UNPOOLED for migrations. In development, Neon CLI writes these values to the solution's ignored .env.local or .env file. On a host, set the variables in the server environment. Keep both URLs out of Angular and version control.

Postgres migrations create the titan_fitness schema. Existing SQL Server records and staff logins stay in SQL Server. For a new database, configure the initial owner and email sender as below, then use the first sign-in flow. Start Angular separately with npm start in its own repository.

## Verification email on Render

Production sends activation and password codes through the Resend HTTPS API. Set these variables on the API web service only.

| Variable | Value |
| --- | --- |
| RESEND_API_KEY | Create a [sending access key](https://resend.com/api-keys) and store it as a Render secret. |
| RESEND_FROM | Use a plain sender address on a [verified domain](https://resend.com/domains). The API adds the Titan Fitness display name. |
| Portal__InitialManagerEmail | Set the first owner's email address. |

For a single-recipient test, use onboarding@resend.dev and send only to the address associated with the Resend account. Verify a domain before inviting other managers. Check the delivery status in Resend after requesting a code. A successful API request alone does not confirm inbox delivery.

Production ignores SMTP settings. In Development, configure both Resend variables to test HTTPS or omit RESEND_API_KEY to keep using local SMTP.

## Local SQL Server and email setup

1. With both Neon variables absent from the environment and development env files, check the DefaultConnection setting or override it using .NET user secrets. Review the target database before applying migrations.
2. Set the initial manager email and configure an SMTP sender. The example uses a Gmail app password entered at a hidden prompt. Never use a personal sign-in password or commit mail credentials.
3. Apply migrations, start the API, then run npm start in the Angular repository.

```powershell
dotnet user-secrets set "Portal:InitialManagerEmail" "manager@example.com" --project TitanFitnessApi
.\Configure-Gmail.ps1 -Sender "sender@example.com"
dotnet ef database update --context AppDBContext --project TitanFitnessApi.Repos --startup-project TitanFitnessApi
dotnet run --project TitanFitnessApi --launch-profile http
```

The Angular development proxy sends /api requests to localhost port 5298. Use the Angular sign-in screen and **Forgot password?** with the configured initial manager address to request the first code. The initial address is accepted only when the Identity store is empty. A pending invitation cannot sign in. The owner can invite or disable managers through **Accounts**. Both activation and password changes require an emailed code. Codes expire after 10 minutes, allow five attempts and are replaced when resent after the one-minute cooldown.

For another local SMTP provider set Mail__Host, Mail__Port, Mail__From, Mail__User and Mail__Password in development user secrets. The sender display name is Titan Fitness. Use a STARTTLS endpoint. Only development supports a local SMTP capture server on loopback without credentials. Development user secrets are local configuration and are not encrypted.

## Operations

Deploy the Angular files and /api under one HTTPS origin. Keep signing keys and data protection keys persistent. The API uses Identity cookies for verified managers and expects an X-Titan-Client header with value portal on writes. Match the server time zone to the gym. All visit and class times use the gym calendar. The schema includes unique visits and bookings and optimistic concurrency for capacity and freeze changes.

```powershell
dotnet build TitanFitnessApi/TitanFitnessApi.csproj
dotnet test TitanFitnessApi.slnx
```
