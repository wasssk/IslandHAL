
public static class SceneTransitionData
{
	public static string SpawnPointId { get; private set; }

	public static void SetSpawnPoint(string spawnPointId)
	{
		SpawnPointId = spawnPointId;
	}

	public static string GetSpawnPoint()
	{
		return SpawnPointId;
	}

	public static void Clear()
	{
		SpawnPointId = null;
	}
}
