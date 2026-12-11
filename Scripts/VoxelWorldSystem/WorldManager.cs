using Godot;
using System;
using System.Collections.Generic;

public partial class WorldManager : Node
{
	private Dictionary<Vector3I,Chunk> _chunksToAdd = new();
	private List<Vector3I> _chunksToRemove = new();
	private ChunkWatcher _chunkWatcher;
	private ChunkRender _chunkRender;

	public void StartInstruments()
	{
		_chunkWatcher.Start();
	}

	private Dictionary<Vector3I,ArrayMesh> BuildMeshes(Dictionary<Vector3I,Chunk> addedChunks)
	{
		Dictionary<Vector3I, (Chunk originChunk, Dictionary<Vector3I,Chunk> neighborChunks)> data = new(); 

		foreach ((Vector3I coordinate, Chunk chunk) in addedChunks)
		{
			data.Add(coordinate,(chunk, ChunkManager.GetNeighborChunks(coordinate)));
		}

		Dictionary<Vector3I,ArrayMesh> arrayMeshes = ChunkRender.Build(data);

		return arrayMeshes;
	}

	private void CreateChunksAndMeshes(List<Vector3I> coordinatesToAdd)
	{
		_chunksToAdd = ChunkManager.CreateChunksFromVectors(coordinatesToAdd);

		Dictionary<Vector3I,Chunk> addedChunks = TerrainGenerator.GenerateTerrainForChunks(_chunksToAdd);

		ChunkManager.AddChunks(addedChunks);

		Dictionary<Vector3I,ArrayMesh> arrayMeshes = BuildMeshes(addedChunks);

		_chunkRender.CreateAndAddMeshes(arrayMeshes);
	}

	private void RemoveChunksAndMeshes(List<Vector3I> coordinatesToRemove)
	{
		_chunksToRemove = ChunkManager.RemoveChunksFromVectors(coordinatesToRemove);

		_chunkRender.RemoveMeshes(_chunksToRemove);
	}

	// TODO: Добавить обновление соседних затронутых чанков
	private void OnCoordinatesChanged(List<Vector3I> coordinatesToAdd, List<Vector3I> coordinatesToRemove)
	{
		CreateChunksAndMeshes(coordinatesToAdd);
		
		RemoveChunksAndMeshes(coordinatesToRemove);
	}
	public override void _Ready()
    {
        _chunkWatcher = GetNode<ChunkWatcher>("ChunkWatcher");
		_chunkWatcher.CoordinatesChanged += OnCoordinatesChanged;

		_chunkRender = GetNode<ChunkRender>("ChunkRender");

		StartInstruments();
    }
}
