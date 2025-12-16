CREATE TABLE [dbo].[Highscores] (
    [Id]          INT            IDENTITY (1, 1) NOT NULL,
    [PlayerName]  NVARCHAR (100) NOT NULL,
    [TimeSeconds] INT            NOT NULL,
    [Moves]       INT            NOT NULL,
    [GameMode]    NVARCHAR (50)  NOT NULL,
    [PlayedAt]    DATETIME       DEFAULT (getdate()) NOT NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);

