# Demos

Small, independent examples for teaching software development.

- [Ambient unit of work](AmbientUnitOfWork/README.md) — EF Core repositories sharing a transaction through `AsyncLocal`, with SQL Server integration tests.
- [EF Core sequence value](EfNextValue/README.md) — reading `NEXT VALUE FOR` from a SQL Server sequence with EF Core before an insert, tested against SQL Server in Testcontainers.

The GitHub Actions workflow builds each demo and runs its SQL Server integration tests on pushes to `main` and on pull requests.
