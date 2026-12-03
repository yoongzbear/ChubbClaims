# ChubbClaims

Chubb claims management system for Take Home Assessment

## Run with Docker Compose

Prerequisite: Docker Desktop or Docker Engine with the Compose plugin.

From the repository root, copy `.env.example` to `.env` and change the local database password if needed. Then run:

```sh
docker compose up --build
```

Open the frontend at <http://localhost:4200>. The frontend routes `/api` requests to the backend inside the Compose network. PostgreSQL stays on the internal network and its data persists in the `postgres_data` volume. On the first start, the backend applies its EF Core migrations automatically.

Stop the services with `docker compose down`. To remove the database and its persisted data too, run `docker compose down -v`.

The demo accounts are Jane Doe (claimant), Alex Lee and Sam Patel (staff), and Morgan Chen (manager). The default values in Compose are for local development only; use a private `.env` file for local overrides.

## Functionalities

The claims management system has 3 roles:

### 1. Claimant

1. Report an incident
2. Track claims
3. Provide additional info if needed
4. View claim status

### 2. Claim staff

1. View claims
2. Assess claims
3. Settle or reject claim
4. See team's workload and performance

### 3. Manager

1. View outstanding claim

## Data Design

### Claim

{
ClaimId: int,
UserId: int,
ClaimType: {0:vehicle, 1:property},
ClaimantName: string,
Description: string,
Amount: float,
Status: {0: applied, 1: reviewing, 2: accepted, 3: settled, 4: rejected},
IncidentDate: date,
SubmittedAt: date,
UpdatedAt: date,
AssignedStaffId: int,
AssignedStaffName: string
}

### User

{
Id: int,
Username: string,
Email: string,
Name: string,
Address: string,
Phone: string,
Role: {Claimant, Staff, Manager}
}
