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

Production sends activation and password codes through the Gmail HTTPS API. Set these variables on the API web service only.

| Variable | Value |
| --- | --- |
| Gmail__ClientId | Google OAuth web client ID |
| Gmail__ClientSecret | Secret from the same web client |
| Gmail__RefreshToken | Offline refresh token authorized by the sender |
| Gmail__SenderEmail | Plain Gmail address of the account that granted access |
| Portal__InitialManagerEmail | First owner's email address |

1. Enable [Gmail API](https://console.cloud.google.com/apis/library/gmail.googleapis.com) and configure Google Auth Platform with the https://www.googleapis.com/auth/gmail.send scope only.
2. For an external app, publish to production before authorization. Tokens issued in Testing expire after seven days for this scope.
3. Create a Web application OAuth client with https://developers.google.com/oauthplayground as its authorized redirect URI.
4. In [OAuth Playground](https://developers.google.com/oauthplayground), select offline access and use your own client credentials. Authorize the send scope as the sender and exchange the authorization code. Store the refresh token, never the short-lived access token. Keep credentials out of source control and frontend settings.
5. Save and deploy the backend. Request a code for an eligible manager and check the inbox. If Google revokes access, authorize again and replace the refresh token.

Production ignores SMTP settings. Development uses local SMTP only when the Gmail section is absent.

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
