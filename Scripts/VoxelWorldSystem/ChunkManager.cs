using Godot;
using System;
using System.Collections.Generic;

public static class ChunkManager
{
	private static readonly Dictionary<Vector3I, Chunk> _chunks = new();
	private static readonly List<Vector3I> _cubeDirs = new(){Vector3I.Right,Vector3I.Left,Vector3I.Up,Vector3I.Down,Vector3I.Forward,Vector3I.Back};

	// Возможно перенести в новый соответсвующий класс с методами инструментами
	public static Vector3I ConvertToChunkPos(Vector3I chunkCoordinate)
	{
		return chunkCoordinate * Chunk.SIZE;
	}

	public static Dictionary<Vector3I,Chunk> CreateChunk(Vector3I coordinate)
	{
		Dictionary<Vector3I,Chunk> addedChunk = new();

		if(_chunks.ContainsKey(coordinate))
			return addedChunk;
		
		Chunk chunk = new();
		_chunks.Add(coordinate,chunk);

		addedChunk.Add(coordinate, chunk);

		return addedChunk;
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

	public static Dictionary<Vector3I,Chunk> CreateAndReturnChunks(List<Vector3I> coordinates)
	{
		Dictionary<Vector3I,Chunk> addedChunks = new();

		foreach (Vector3I coordinate in coordinates)
		{
			if(_chunks.ContainsKey(coordinate))
			continue;
		
			Chunk chunk = new();
			addedChunks.Add(coordinate,chunk);
		}

		return addedChunks;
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

	public static List<Vector3I> RemoveChunks(List<Vector3I> coordinates)
	{
		List<Vector3I> newCoordinates = new();

		foreach (Vector3I coordinate in coordinates)
		{
			if(!_chunks.ContainsKey(coordinate))
				continue;

			_chunks.Remove(coordinate);
			newCoordinates.Add(coordinate);
		}	
		return newCoordinates;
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
