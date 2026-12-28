## Security review rules
- Flag any FromSqlRaw, SqlQueryRaw or ExecuteSqlRaw call.
- Flag secrets, connection strings or keys in code or config.
- Flag new package references; name the package and its owner.
- Flag endpoints without an authorization policy.
