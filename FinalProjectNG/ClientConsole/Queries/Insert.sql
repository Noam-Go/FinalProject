Insert Into [dbo].[UsersTbl] ([Role], [Username], [PasswordHash], [Email], [Country]) Values (
0, 'admin', 'hash_admin_123', 'admin@openmic.com', 'Israel'),
(1, 'noa_beats', 'hash_noa_123', 'noa@example.com', 'Israel'),
(1, 'liam_vibes', 'hash_liam_123', 'liam@example.com', 'UK'),
(2, 'kai_sound', 'hash_kai_123', 'kai@example.com', 'USA'),
(2, 'mira_echo', 'hash_mira_123', 'mira@example.com', 'Canada'),
(2, 'mega_star', 'hash_mega_123', 'mega@example.com', 'USA');
Insert Into [dbo].[AdminsTbl] (Id) Values (1);
Insert Into [dbo].[ListenersTbl] (Id) Values (2), (3);
Insert Into [dbo].[ArtistsTbl] (Id, [StageName], [Bio], [ListenerCount], [IsApproved]) Values (
4, 'KAI', 'Lo-fi and jazz-infused hip-hop producer from Chicago.', 14500, 1),
(5, 'Mira Echo', 'Garage punk and indie rock recorded in a basement.', 4200, 1),
(6, 'MegaStar', 'Mainstream pop artist over the indie listener cap.', 250000, 0);
Insert Into [dbo].[GenresTbl] ([Name], [ParentId]) Values (
'Hip-Hop', null),
('Rock', null),
('Jazz', null);
Insert Into [dbo].[GenresTbl] ([Name], [ParentId]) Values (
'Jazz Rap', 1),
('Boom Bap', 1),
('Conscious Hip-Hop', 1),
('Punk', 2);
Insert Into [dbo].[AlbumsTbl] ([Name], [ReleaseType], [ArtistId], [ReleaseDate]) Values (
'Midnight Tape', 1, 4, '2025-11-15'),
('Concrete Static', 0, 5, '2026-02-10');
Insert Into [dbo].[SongsTbl] ([Name], [ArtistId], [AlbumId], [GenreId], [FilePath], [DurationSecs], [ReleaseDate]) Values (
'Rain on 5th', 4, 1, 4, 'clips/rain_on_5th.mp3', 30, '2025-11-15'),
('Dusty MPC', 4, 1, 5, 'clips/dusty_mpc.mp3', 28, '2025-11-15'),
('Basement Amp', 5, 2, 7, 'clips/basement_amp.mp3', 25, '2026-02-10'),
('Late Walk', 4, null, 3, 'clips/late_walk.mp3', 29, '2026-04-02');
Insert Into [dbo].[PlaylistsTbl] ([Name], [OwnerId], [CreationDate]) Values (
'Late Night Study', 2, '2026-03-01'),
('Skate Session', 3, '2026-03-05');
Insert Into [dbo].[ListenerFavGenresTbl] ([ListenerId], [GenreId]) Values (
2, 4),
(2, 5),
(3, 2),
(3, 7);
Insert Into [dbo].[PlaylistSongsTbl] ([PlaylistId], [SongId]) Values (
1, 1),
(1, 2),
(1, 4),
(2, 3);