USE [CarePulse360]
GO

/****** Object:  Table [Consultation].[Appointments]    Script Date: 03/12/2026 09:14:20 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [Consultation].[Appointments](
	[Id] [uniqueidentifier] NOT NULL,
	[IdPatient] [uniqueidentifier] NOT NULL,
	[IdDoctor] [uniqueidentifier] NOT NULL,
	[IdConsultingRoom] [uniqueidentifier] NOT NULL,
	[Status] [int] NOT NULL,
	[StartTime] [datetime2](7) NOT NULL,
	[EndTime] [datetime2](7) NOT NULL,
 CONSTRAINT [PK_Appointments] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [Consultation].[Appointments]  WITH CHECK ADD  CONSTRAINT [FK_Appointments_ConsultingRooms] FOREIGN KEY([IdConsultingRoom])
REFERENCES [Consultation].[ConsultingRooms] ([Id])
GO

ALTER TABLE [Consultation].[Appointments] CHECK CONSTRAINT [FK_Appointments_ConsultingRooms]
GO

ALTER TABLE [Consultation].[Appointments]  WITH CHECK ADD  CONSTRAINT [FK_Appointments_Doctors] FOREIGN KEY([IdDoctor])
REFERENCES [Consultation].[Doctors] ([Id])
GO

ALTER TABLE [Consultation].[Appointments] CHECK CONSTRAINT [FK_Appointments_Doctors]
GO

ALTER TABLE [Consultation].[Appointments]  WITH CHECK ADD  CONSTRAINT [FK_Appointments_Patients] FOREIGN KEY([IdPatient])
REFERENCES [Consultation].[Patients] ([Id])
GO

ALTER TABLE [Consultation].[Appointments] CHECK CONSTRAINT [FK_Appointments_Patients]
GO


