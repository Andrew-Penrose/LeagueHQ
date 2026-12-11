# LeagueHQ
Home of your fantasy league. A full-stack fantasy companion application for league management, historical statistics, side games and financial tracking.

## Database Setup
The following are the steps required to set up the database for LeagueHQ.

1. Install and start Docker Desktop
2. Create a .env file in the repository root with a POSTGRES_PASSWORD variable. See .env.example for an example.
3. Start PostgreSQL:
    ```bash
    docker compose up -d
    ```
4. Verify PostgreSQL is accepting connections:
    ```bash
    docker compose exec db pg_isready -U leaguehq -d leaguehq
    ```
5. Stop the database when finished:
    ```bash
    docker compose down
    ```

## Database Connection
The local PostgreSQL is accessible at:
- **Host:** localhost
- **Port:** 5433
- **Database:** leaguehq
- **Username:** leaguehq
- **Password:** The value configured in your .env file.

## Data Persistence

Database data is stored in a Docker-managed name volume and persists when the container is stopped or recreated using the same volume.

**Warning:** Running docker compose down -v also removes the Compose-managed database volume and deletes its stored data. Use this command only when intentionally resetting the local database.

## Running Tests

LeagueHQ uses xUnit for backend testing, providing a foundation for automated tests as the application grows.

Backend tests are located in:
 ```bash
 tests/LeagueHQ.Api.Tests
 ```

 The tests can be run through the VS Code testing panel or executed from the command line.

 To run the tests from the repository root:
 ```bash
 dotnet test
```