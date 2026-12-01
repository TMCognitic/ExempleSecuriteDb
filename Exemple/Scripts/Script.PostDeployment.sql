IF NOT EXISTS (SELECT * FROM sys.syslogins WHERE [name] = N'AppUser')
BEGIN
	CREATE LOGIN [AppUser] WITH PASSWORD=N'Test!1234=';
END

IF NOT EXISTS (SELECT * FROM sys.sysusers WHERE [name] = N'AppUser')
BEGIN
	CREATE USER [AppUser] FOR LOGIN [AppUser];
	ALTER ROLE [AppUserRole] ADD MEMBER [AppUser];
END