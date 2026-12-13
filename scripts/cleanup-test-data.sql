SET XACT_ABORT ON;

BEGIN TRANSACTION;

DECLARE @TestTracks TABLE (Id uniqueidentifier PRIMARY KEY);

INSERT INTO @TestTracks (Id)
SELECT DISTINCT track.Id
FROM dbo.Tracks AS track
LEFT JOIN dbo.Artists AS artist ON artist.Id = track.ArtistId
WHERE track.Title IN ('Atomic Test', 'Smoke Artist 6022')
   OR artist.Name IN ('Atomic Test', 'Smoke Artist 6022')
   OR track.ReleaseDate = CONVERT(date, '0001-01-01');

DECLARE @DeletedDistributions int;
DECLARE @DeletedTracks int;
DECLARE @DeletedArtists int;

DELETE distribution
FROM dbo.TrackDistributions AS distribution
INNER JOIN @TestTracks AS testTrack ON testTrack.Id = distribution.TrackId;
SET @DeletedDistributions = @@ROWCOUNT;

DELETE track
FROM dbo.Tracks AS track
INNER JOIN @TestTracks AS testTrack ON testTrack.Id = track.Id;
SET @DeletedTracks = @@ROWCOUNT;

DELETE artist
FROM dbo.Artists AS artist
WHERE artist.Name IN ('Atomic Test', 'Smoke Artist 6022')
  AND NOT EXISTS (SELECT 1 FROM dbo.Tracks AS track WHERE track.ArtistId = artist.Id);
SET @DeletedArtists = @@ROWCOUNT;

COMMIT TRANSACTION;

SELECT @DeletedArtists AS DeletedArtists,
       @DeletedTracks AS DeletedTracks,
       @DeletedDistributions AS DeletedDistributions;
