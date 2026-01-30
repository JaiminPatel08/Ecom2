USE [UrbanStoreDB]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[store].[WeeklyBestSellers]') AND type in (N'U'))
BEGIN
    CREATE TABLE [store].[WeeklyBestSellers](
        [WeeklyBestSellerId] [int] IDENTITY(1,1) NOT NULL,
        [ProductId] [int] NOT NULL,
        [StartDate] [datetime2](7) NOT NULL,
        [EndDate] [datetime2](7) NOT NULL,
        [IsActive] [bit] NOT NULL DEFAULT ((1)),
        [CreatedAt] [datetime2](7) NOT NULL DEFAULT (sysutcdatetime()),
        CONSTRAINT [PK_WeeklyBestSellers] PRIMARY KEY CLUSTERED 
        (
            [WeeklyBestSellerId] ASC
        ),
        CONSTRAINT [CK_WeeklyBestSellers_DateRange] CHECK ([StartDate] <= [EndDate])
    ) ON [PRIMARY]
END
GO

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[store].[FK_WeeklyBestSellers_Products_ProductId]') AND parent_object_id = OBJECT_ID(N'[store].[WeeklyBestSellers]'))
BEGIN
    ALTER TABLE [store].[WeeklyBestSellers]  WITH CHECK ADD  CONSTRAINT [FK_WeeklyBestSellers_Products_ProductId] FOREIGN KEY([ProductId])
    REFERENCES [store].[Products] ([ProductId])
    ON DELETE NO ACTION
    
    ALTER TABLE [store].[WeeklyBestSellers] CHECK CONSTRAINT [FK_WeeklyBestSellers_Products_ProductId]
END
GO

-- Create Index for performance
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = N'IX_WeeklyBestSellers_ProductId' AND object_id = OBJECT_ID(N'[store].[WeeklyBestSellers]'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_WeeklyBestSellers_ProductId] ON [store].[WeeklyBestSellers]
    (
        [ProductId] ASC
    )
END
GO

-- Create Index for Date Range queries
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = N'IX_WeeklyBestSellers_DateRange' AND object_id = OBJECT_ID(N'[store].[WeeklyBestSellers]'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_WeeklyBestSellers_DateRange] ON [store].[WeeklyBestSellers]
    (
        [StartDate] ASC,
        [EndDate] ASC,
        [IsActive] ASC
    )
END
GO
