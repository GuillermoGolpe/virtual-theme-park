-- DROP SCHEMA dbo;

CREATE SCHEMA dbo;
-- ParqueTematicoVirtual.dbo.Attractions definition

-- Drop table

-- DROP TABLE ParqueTematicoVirtual.dbo.Attractions;

CREATE TABLE ParqueTematicoVirtual.dbo.Attractions (
	Id uniqueidentifier NOT NULL,
	Name nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[Type] nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	MinAge bigint NOT NULL,
	Capacity bigint NOT NULL,
	VisitorCount bigint NOT NULL,
	Description nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
	CONSTRAINT PK_Attractions PRIMARY KEY (Id)
);


-- ParqueTematicoVirtual.dbo.Rewards definition

-- Drop table

-- DROP TABLE ParqueTematicoVirtual.dbo.Rewards;

CREATE TABLE ParqueTematicoVirtual.dbo.Rewards (
	Id uniqueidentifier NOT NULL,
	Name nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	Description nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	Price bigint NOT NULL,
	Stock bigint NOT NULL,
	RequiredLevel nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
	CONSTRAINT PK_Rewards PRIMARY KEY (Id)
);


-- ParqueTematicoVirtual.dbo.SpecialEvents definition

-- Drop table

-- DROP TABLE ParqueTematicoVirtual.dbo.SpecialEvents;

CREATE TABLE ParqueTematicoVirtual.dbo.SpecialEvents (
	Id uniqueidentifier NOT NULL,
	Name nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	AdditionalCost decimal(18,2) NOT NULL,
	RemainingTickets int NOT NULL,
	[Date] datetime2 NOT NULL,
	CONSTRAINT PK_SpecialEvents PRIMARY KEY (Id)
);


-- ParqueTematicoVirtual.dbo.SystemConfigurations definition

-- Drop table

-- DROP TABLE ParqueTematicoVirtual.dbo.SystemConfigurations;

CREATE TABLE ParqueTematicoVirtual.dbo.SystemConfigurations (
	Id uniqueidentifier NOT NULL,
	[Key] nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	Value nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
	CONSTRAINT PK_SystemConfigurations PRIMARY KEY (Id)
);


-- ParqueTematicoVirtual.dbo.Users definition

-- Drop table

-- DROP TABLE ParqueTematicoVirtual.dbo.Users;

CREATE TABLE ParqueTematicoVirtual.dbo.Users (
	Id uniqueidentifier NOT NULL,
	Password nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	FirstName nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS DEFAULT N'' NOT NULL,
	LastName nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS DEFAULT N'' NOT NULL,
	Email nvarchar(450) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	IsAdmin bit NOT NULL,
	IsOperator bit NOT NULL,
	IsVisitor bit NOT NULL,
	Nfc uniqueidentifier DEFAULT '00000000-0000-0000-0000-000000000000' NOT NULL,
	CONSTRAINT AK_Users_Email UNIQUE (Email),
	CONSTRAINT AK_Users_Nfc UNIQUE (Nfc),
	CONSTRAINT PK_Users PRIMARY KEY (Id)
);


-- ParqueTematicoVirtual.dbo.[__EFMigrationsHistory] definition

-- Drop table

-- DROP TABLE ParqueTematicoVirtual.dbo.[__EFMigrationsHistory];

CREATE TABLE ParqueTematicoVirtual.dbo.[__EFMigrationsHistory] (
	MigrationId nvarchar(150) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	ProductVersion nvarchar(32) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	CONSTRAINT PK___EFMigrationsHistory PRIMARY KEY (MigrationId)
);


-- ParqueTematicoVirtual.dbo.AttractionEntryRecords definition

-- Drop table

-- DROP TABLE ParqueTematicoVirtual.dbo.AttractionEntryRecords;

CREATE TABLE ParqueTematicoVirtual.dbo.AttractionEntryRecords (
	Id uniqueidentifier NOT NULL,
	UserId uniqueidentifier NOT NULL,
	AttractionId uniqueidentifier NOT NULL,
	[DateTime] datetime2 NOT NULL,
	EventId uniqueidentifier NULL,
	PendingForRanking bit DEFAULT CONVERT([bit],(1)) NOT NULL,
	PointsAdded int NULL,
	StrategyUsed nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
	CONSTRAINT PK_AttractionEntryRecords PRIMARY KEY (Id),
	CONSTRAINT FK_AttractionEntryRecords_Attractions_AttractionId FOREIGN KEY (AttractionId) REFERENCES ParqueTematicoVirtual.dbo.Attractions(Id) ON DELETE CASCADE,
	CONSTRAINT FK_AttractionEntryRecords_SpecialEvents_EventId FOREIGN KEY (EventId) REFERENCES ParqueTematicoVirtual.dbo.SpecialEvents(Id),
	CONSTRAINT FK_AttractionEntryRecords_Users_UserId FOREIGN KEY (UserId) REFERENCES ParqueTematicoVirtual.dbo.Users(Id) ON DELETE CASCADE
);
 CREATE NONCLUSTERED INDEX IX_AttractionEntryRecords_AttractionId ON ParqueTematicoVirtual.dbo.AttractionEntryRecords (  AttractionId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;
 CREATE NONCLUSTERED INDEX IX_AttractionEntryRecords_EventId ON ParqueTematicoVirtual.dbo.AttractionEntryRecords (  EventId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;
 CREATE NONCLUSTERED INDEX IX_AttractionEntryRecords_UserId ON ParqueTematicoVirtual.dbo.AttractionEntryRecords (  UserId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;


-- ParqueTematicoVirtual.dbo.AttractionSpecialEvent definition

-- Drop table

-- DROP TABLE ParqueTematicoVirtual.dbo.AttractionSpecialEvent;

CREATE TABLE ParqueTematicoVirtual.dbo.AttractionSpecialEvent (
	AttractionsId uniqueidentifier NOT NULL,
	SpecialEventId uniqueidentifier NOT NULL,
	CONSTRAINT PK_AttractionSpecialEvent PRIMARY KEY (AttractionsId,SpecialEventId),
	CONSTRAINT FK_AttractionSpecialEvent_Attractions_AttractionsId FOREIGN KEY (AttractionsId) REFERENCES ParqueTematicoVirtual.dbo.Attractions(Id) ON DELETE CASCADE,
	CONSTRAINT FK_AttractionSpecialEvent_SpecialEvents_SpecialEventId FOREIGN KEY (SpecialEventId) REFERENCES ParqueTematicoVirtual.dbo.SpecialEvents(Id) ON DELETE CASCADE
);
 CREATE NONCLUSTERED INDEX IX_AttractionSpecialEvent_SpecialEventId ON ParqueTematicoVirtual.dbo.AttractionSpecialEvent (  SpecialEventId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;


-- ParqueTematicoVirtual.dbo.Incident definition

-- Drop table

-- DROP TABLE ParqueTematicoVirtual.dbo.Incident;

CREATE TABLE ParqueTematicoVirtual.dbo.Incident (
	AttractionId uniqueidentifier NOT NULL,
	Value nvarchar(450) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	Finish datetime2 NULL,
	[Start] datetime2 DEFAULT '0001-01-01T00:00:00.0000000' NOT NULL,
	IsMaintenance bit DEFAULT CONVERT([bit],(0)) NOT NULL,
	CONSTRAINT PK_Incident PRIMARY KEY (AttractionId,Value),
	CONSTRAINT FK_Incident_Attractions_AttractionId FOREIGN KEY (AttractionId) REFERENCES ParqueTematicoVirtual.dbo.Attractions(Id) ON DELETE CASCADE
);


-- ParqueTematicoVirtual.dbo.PreventiveMaintenance definition

-- Drop table

-- DROP TABLE ParqueTematicoVirtual.dbo.PreventiveMaintenance;

CREATE TABLE ParqueTematicoVirtual.dbo.PreventiveMaintenance (
	Description nvarchar(450) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	StartDate datetime2 NULL,
	AttractionId uniqueidentifier NOT NULL,
	Duration bigint DEFAULT CONVERT([bigint],(0)) NOT NULL,
	CONSTRAINT PK_PreventiveMaintenance PRIMARY KEY (Description),
	CONSTRAINT FK_PreventiveMaintenance_Attractions_AttractionId FOREIGN KEY (AttractionId) REFERENCES ParqueTematicoVirtual.dbo.Attractions(Id) ON DELETE CASCADE
);
 CREATE NONCLUSTERED INDEX IX_PreventiveMaintenance_AttractionId ON ParqueTematicoVirtual.dbo.PreventiveMaintenance (  AttractionId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;


-- ParqueTematicoVirtual.dbo.VisitorProfile definition

-- Drop table

-- DROP TABLE ParqueTematicoVirtual.dbo.VisitorProfile;

CREATE TABLE ParqueTematicoVirtual.dbo.VisitorProfile (
	Id uniqueidentifier NOT NULL,
	BirthDate datetime2 NULL,
	Membership nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	DailyPoints int NOT NULL,
	CurrentAttractionId uniqueidentifier NULL,
	UserId uniqueidentifier NULL,
	TotalPoints bigint NOT NULL,
	CONSTRAINT PK_VisitorProfile PRIMARY KEY (Id),
	CONSTRAINT FK_VisitorProfile_Attractions_CurrentAttractionId FOREIGN KEY (CurrentAttractionId) REFERENCES ParqueTematicoVirtual.dbo.Attractions(Id),
	CONSTRAINT FK_VisitorProfile_Users_UserId FOREIGN KEY (UserId) REFERENCES ParqueTematicoVirtual.dbo.Users(Id)
);
 CREATE NONCLUSTERED INDEX IX_VisitorProfile_CurrentAttractionId ON ParqueTematicoVirtual.dbo.VisitorProfile (  CurrentAttractionId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;
 CREATE UNIQUE NONCLUSTERED INDEX IX_VisitorProfile_UserId ON ParqueTematicoVirtual.dbo.VisitorProfile (  UserId ASC  )  
	 WHERE  ([UserId] IS NOT NULL)
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;


-- ParqueTematicoVirtual.dbo.PurchaseRecord definition

-- Drop table

-- DROP TABLE ParqueTematicoVirtual.dbo.PurchaseRecord;

CREATE TABLE ParqueTematicoVirtual.dbo.PurchaseRecord (
	Id uniqueidentifier NOT NULL,
	PurchaseTime datetime2 NOT NULL,
	PurchasedRewardId uniqueidentifier NOT NULL,
	VisitorProfileId uniqueidentifier NULL,
	CONSTRAINT PK_PurchaseRecord PRIMARY KEY (Id),
	CONSTRAINT FK_PurchaseRecord_Rewards_PurchasedRewardId FOREIGN KEY (PurchasedRewardId) REFERENCES ParqueTematicoVirtual.dbo.Rewards(Id) ON DELETE CASCADE,
	CONSTRAINT FK_PurchaseRecord_VisitorProfile_VisitorProfileId FOREIGN KEY (VisitorProfileId) REFERENCES ParqueTematicoVirtual.dbo.VisitorProfile(Id)
);
 CREATE NONCLUSTERED INDEX IX_PurchaseRecord_PurchasedRewardId ON ParqueTematicoVirtual.dbo.PurchaseRecord (  PurchasedRewardId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;
 CREATE NONCLUSTERED INDEX IX_PurchaseRecord_VisitorProfileId ON ParqueTematicoVirtual.dbo.PurchaseRecord (  VisitorProfileId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;


-- ParqueTematicoVirtual.dbo.Ticket definition

-- Drop table

-- DROP TABLE ParqueTematicoVirtual.dbo.Ticket;

CREATE TABLE ParqueTematicoVirtual.dbo.Ticket (
	QRCode uniqueidentifier NOT NULL,
	VisitDate datetime2 NOT NULL,
	SpecialEventId uniqueidentifier NULL,
	VisitorProfileId uniqueidentifier DEFAULT '00000000-0000-0000-0000-000000000000' NOT NULL,
	CONSTRAINT PK_Ticket PRIMARY KEY (QRCode),
	CONSTRAINT FK_Ticket_SpecialEvents_SpecialEventId FOREIGN KEY (SpecialEventId) REFERENCES ParqueTematicoVirtual.dbo.SpecialEvents(Id) ON DELETE CASCADE,
	CONSTRAINT FK_Ticket_VisitorProfile_VisitorProfileId FOREIGN KEY (VisitorProfileId) REFERENCES ParqueTematicoVirtual.dbo.VisitorProfile(Id) ON DELETE CASCADE
);
 CREATE NONCLUSTERED INDEX IX_Ticket_SpecialEventId ON ParqueTematicoVirtual.dbo.Ticket (  SpecialEventId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;
 CREATE NONCLUSTERED INDEX IX_Ticket_VisitorProfileId ON ParqueTematicoVirtual.dbo.Ticket (  VisitorProfileId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;
