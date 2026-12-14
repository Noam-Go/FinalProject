Create Table [dbo].[UsersTbl] (
[Id] int identity(1,1) primary key,
[Role] int not null,
[Username] varchar(50) not null unique,
[PasswordHash] varchar(255) not null,
[Email] varchar(100) not null unique,
[Country] varchar(50) not null
);
Create Table [dbo].[AdminsTbl] ( Id int primary key foreign key references [dbo].[UsersTbl]([Id]) );
Create Table [dbo].[ListenersTbl] ( Id int primary key foreign key references [dbo].[UsersTbl]([Id]) );
Create Table [dbo].[ArtistsTbl] ( Id int primary key foreign key references [dbo].[UsersTbl]([Id]), 
[StageName] varchar(50) not null unique,
[Bio] varchar(500) not null,
[ListenerCount] int not null default 0,
[IsApproved] bit not null default 0
);
Create Table [dbo].[GenresTbl] (
[Id] int identity(1,1) primary key,
[Name] varchar(50) not null unique,
[ParentId] int null foreign key references [dbo].[GenresTbl]([Id])
);
Create Table [dbo].[AlbumsTbl] (
[Id] int identity(1,1) primary key,
[Name] varchar(100) not null,
[ReleaseType] int not null Constraint [CK_AlbumsTbl_ReleaseType] check ([ReleaseType] in (0, 1, 2)),
[ArtistId] int not null foreign key references [dbo].[ArtistsTbl]([Id]),
[ReleaseDate] date not null
);
Create Table [dbo].[SongsTbl] (
[Id] int identity(1,1) primary key,
[Name] varchar(100) not null,
[ArtistId] int not null foreign key references [dbo].[ArtistsTbl]([Id]),
[AlbumId] int null foreign key references [dbo].[AlbumsTbl]([Id]),
[GenreId] int not null foreign key references [dbo].[GenresTbl]([Id]),
[FilePath] varchar(255) not null,
[DurationSecs] int not null,
[ReleaseDate] date not null
);
Create Table [dbo].[PlaylistsTbl] (
[Id] int identity(1,1) primary key,
[Name] varchar(100) not null,
[ListenerId] int not null foreign key references [dbo].[ListenersTbl]([Id]),
[CreationDate] date not null default getdate()
);
Create Table [dbo].[ListenerFavGenresTbl] (
[ListenerId] int not null foreign key references [dbo].[ListenersTbl]([Id]),
[GenreId] int not null foreign key references [dbo].[GenresTbl]([Id]),
primary key ([ListenerId], [GenreId])
);
Create Table [dbo].[PlaylistSongsTbl] (
[PlaylistId] int not null foreign key references [dbo].[PlaylistsTbl]([Id]),
[SongId] int not null foreign key references [dbo].[SongsTbl]([Id]),
primary key ([PlaylistId], [SongId])
);