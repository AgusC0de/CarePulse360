USE [master]
GO
CREATE LOGIN [AdminCarePluse360] WITH PASSWORD=N'C4r3Puls3Thr3Six71!', DEFAULT_DATABASE=[CarePulse360], CHECK_EXPIRATION=OFF, CHECK_POLICY=OFF
GO
use [master]
GO
GRANT CONNECT SQL TO [AdminCarePluse360]
GO



------------------------------------------

USE [CarePulse360]
GO
CREATE USER [AdminCarePluse360] FOR LOGIN [AdminCarePluse360] WITH DEFAULT_SCHEMA=[dbo]
GO
