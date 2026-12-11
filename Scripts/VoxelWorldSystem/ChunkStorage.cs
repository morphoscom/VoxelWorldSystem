using Godot;
using System;
using System.Collections.Generic;

public static class ChunkStorage
{
	private static readonly Dictionary<Vector3I, Chunk> _chunks = new();
	private static readonly List<Vector3I> _cubeDirs = new(){Vector3I.Right,Vector3I.Left,Vector3I.Up,Vector3I.Down,Vector3I.Forward,Vector3I.Back};

	// Возможно перенести в новый соответсвующий класс с методами инструментами
	public static Vector3I ConvertToChunkPos(Vector3I chunkCoordinate)
	{
		return chunkCoordinate * Chunk.SIZE;
	}

	public static Dictionary<Vector3I,Chunk> CreateChunkFromVector(Vector3I coordinate)
	{
		Dictionary<Vector3I,Chunk> createdChunk = new();

		Chunk chunk = new();

		createdChunk.Add(coordinate, chunk);

		return createdChunk;
	}

	public static void AddChunk(Vector3I coordinate, Chunk chunk)
	{
		if (_chunks.ContainsKey(coordinate))
			return;

		_chunks.Add(coordinate,chunk);
	}

	public static void RemoveChunk(Vector3I coordinate)
	{
		if(!_chunks.ContainsKey(coordinate))
			return;
		
		_chunks.Remove(coordinate);
	}

	public static Dictionary<Vector3I,Chunk> CreateChunksFromVectors(List<Vector3I> coordinates)
	{
		Dictionary<Vector3I,Chunk> createdChunks = new();

		foreach (Vector3I coordinate in coordinates)
		{
			Chunk chunk = new();
			createdChunks.Add(coordinate,chunk);
		}

		return createdChunks;
	}

	public static void AddChunks(Dictionary<Vector3I, Chunk> chunks)
	{
		foreach ((Vector3I coordinate, Chunk chunk) in chunks)
		{
			if (_chunks.ContainsKey(coordinate))
				continue;

			_chunks.Add(coordinate,chunk);
		}
	}

	public static List<Vector3I> RemoveChunksFromVectors(List<Vector3I> coordinates)
	{
		List<Vector3I> RemovedChunkCoordinates = new();

		foreach (Vector3I coordinate in coordinates)
		{
			if(!_chunks.ContainsKey(coordinate))
				continue;

			_chunks.Remove(coordinate);
			RemovedChunkCoordinates.Add(coordinate);
		}	
		return RemovedChunkCoordinates;
	}

	public static Dictionary<Vector3I,Chunk> GetNeighborChunks(Vector3I coordinate)
	{
		Dictionary<Vector3I,Chunk> neighborChunks = new();

		if (!_chunks.TryGetValue(coordinate, out Chunk originChunk))
			return neighborChunks;

		foreach (Vector3I direction in _cubeDirs)
		{
			if (_chunks.TryGetValue(coordinate + direction, out Chunk neighborChunk))
			{
				neighborChunks.Add(coordinate + direction, neighborChunk);
			}
			else
			{
				neighborChunks.Add(coordinate + direction, new Chunk());
			}
		}
		
		return neighborChunks;
	}
}
