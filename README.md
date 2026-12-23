# Titan Fitness API

The .NET 10 web host serves the Angular staff portal. Run the following from the solution directory using PowerShell and a local SQL Server development database.

## Development

1. Check the DefaultConnection setting or override it using .NET user secrets. Review the target database before applying migrations.
2. Set the initial manager email and configure an SMTP sender. The example uses a Gmail app password entered at a hidden prompt. Never use a personal sign-in password or commit mail credentials.
3. Apply migrations, start the API, then run npm start in the Angular repository.

```powershell
dotnet user-secrets set "Portal:InitialManagerEmail" "manager@example.com" --project TitanFitnessApi
.\Configure-Gmail.ps1 -Sender "sender@example.com"
dotnet ef database update --project TitanFitnessApi.Repos --startup-project TitanFitnessApi
dotnet run --project TitanFitnessApi --launch-profile http
```

The Angular development proxy sends /api requests to localhost port 5298. Use the Angular sign-in screen and **Forgot password?** with the configured initial manager address to request the first code. The initial address is accepted only when the Identity store is empty. A pending invitation cannot sign in. A manager can invite another trusted manager through **Manager access**. Both activation and password changes require an emailed code. Codes expire after 10 minutes, allow five attempts and are replaced when resent after the one-minute cooldown.

For another SMTP provider set Mail__Host, Mail__Port, Mail__From, Mail__User and Mail__Password through the deployment secret store. The sender display name is Titan Fitness. Use a STARTTLS endpoint. Only development supports a local SMTP capture server on loopback without credentials. Development user secrets are local configuration and are not encrypted.

## Operations

Deploy the Angular files and /api under one HTTPS origin. Keep signing keys and data protection keys persistent. The API uses Identity cookies for verified managers and expects an X-Titan-Client header with value portal on writes. Match the server time zone to the gym. All visit and class times use the gym calendar. The schema includes unique visits and bookings and optimistic concurrency for capacity and freeze changes.

```powershell
dotnet build TitanFitnessApi/TitanFitnessApi.csproj
dotnet test TitanFitnessApi.slnx
```
