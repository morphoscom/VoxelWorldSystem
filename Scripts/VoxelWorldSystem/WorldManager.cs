using Godot;
using System;

public partial class WorldManager : Node
{
	private ChunkWatcher _chunkWatcher;
    public override void _Ready()
    {
        _chunkWatcher = GetNode<ChunkWatcher>("ChunkWatcher");
    }

	public void Start()
	{
		_chunkWatcher.Start();
	}
}
