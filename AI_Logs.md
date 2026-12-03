# AI tools used:

1. Grok Build
2. Codex on Visual Studio Code

# Prompt:

## Prompt 1

i am building a claim management system and I want to begin with the backend functions using .NET API framework. currently using postgresql as set up locally in Docker but unable to connect with the backend project
create APIs for each of these functionalities:
claimant:

1. report incident
2. track claim
3. provide additional info
4. view decisions

claim staff

1. view claims
2. assess claims
3. settle or reject claim
4. see team's workload and performance

manager

1. view outstanding claim

data design:
claim
id, userID, claimType: {0:vehicle, 1:property}, description, amount, status: {0: applied, 1: reviewing, 2: accepted, 3: settled, 4: rejected}, incidentDate, submittedAt, updatedAt

user
id, username, email, name, address, phone

## Prompt 2

Create a simple frontend page to use all APIs in the backend for three users: Claimant, Claim Staff and Manager where they can easily switch between accounts. The frontend uses Angular framework

claimant:

1. report incident
2. track claim
3. provide additional info
4. view decisions

claim staff

1. view claims
2. assess claims
3. settle or reject claim
4. see team's workload and performance

manager

1. view outstanding claim

## Prompt 3

Create the docker compose for the backend and frotnend including the database
