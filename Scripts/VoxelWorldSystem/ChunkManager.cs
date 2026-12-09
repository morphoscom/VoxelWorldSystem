using Godot;
using System;
using System.Collections.Generic;

public static class ChunkManager
{
	private static readonly Dictionary<Vector3I, Chunk> _chunks = new();

	// Возможно перенести в новый соответсвующий класс с методами инструментами
	public static Vector3I ConvertToChunkPos(Vector3I chunkCoordinate)
	{
		return chunkCoordinate * Chunk.SIZE;
	}

	public static void AddChunk(Vector3I coordinate)
	{
		if(_chunks.ContainsKey(coordinate))
			return;
		
		Chunk chunk = new();
		_chunks.Add(coordinate,chunk);
	}

	public static void RemoveChunk(Vector3I coordinate)
	{
		if(!_chunks.ContainsKey(coordinate))
			return;
		
		_chunks.Remove(coordinate);
	}

	public static void AddChunks(List<Vector3I> coordinates)
	{
		foreach (Vector3I coordinate in coordinates)
		{
			if(_chunks.ContainsKey(coordinate))
			continue;
		
			Chunk chunk = new();
			_chunks.Add(coordinate,chunk);
		}
	}

	public static void RemoveChunks(List<Vector3I> coordinates)
	{
		foreach (Vector3I coordinate in coordinates)
		{
			if(!_chunks.ContainsKey(coordinate))
				continue;

			_chunks.Remove(coordinate);
		}	
	}
}
