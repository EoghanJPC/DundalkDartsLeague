Dundalk & District Darts League API

A REST API and Blazor website for running a local darts league: teams, players,
fixtures, live scoring by captains, league tables and player stats.

Live site
- Website: https://dddl-web-eoghanc-f7ehhzh6a9gme5e6.swedencentral-01.azurewebsites.net/
- Note: free Azure tier - the first load after a quiet spell can take up to a minute.

Users
- League admin: manages teams, players and venues
- Team captain: enters scores for their own fixtures and signs results
- Anyone: views tables, fixtures, results and stats

Running it locally
1. Open DundalkDartsLeague.slnx in Visual Studio 2026 (.NET 10)
2. Right-click the API project > Manage User Secrets and add:
   ConnectionStrings:DefaultConnection, Jwt:Key, SeedAdmin:Email, SeedAdmin:Password,
   SeedCaptain1:Email/Password/Team, SeedCaptain2:Email/Password/Team
3. Set both the API and Web projects to start, then press F5
   (the database is created and seeded on first run)

Design
- Projects: Api (controllers > services > repositories), Shared (DTOs), Web (Blazor), Tests
- Tables: Divisions, Teams, Players, Venues, Seasons, Competitions, Fixtures, Games + Identity
- One-to-many: Division > Teams, Team > Players, Fixture > Games
- API spec: docs/openapi.json



Testing
- Unit tests: xUnit tests, using Moq for the repositories 
- Postman: Postman/DDDL.postman_collection.json, run against the live API 