using Godot;
using System;
using System.Collections.Generic;

public static class TerrainGenerator
{
	private static short _amplitude = 50;
	private static short _offset = 50;
	private static FastNoiseLite _fastNoiseLite = new();
	private static RandomNumberGenerator _randomNumberGenerator = new();
	private static int _seed = 0;


	public static void RandomizeNoiseSeed()
	{
		_randomNumberGenerator.Randomize();
		_seed = (int)_randomNumberGenerator.Seed;
		_fastNoiseLite.Seed = _seed;
	}

	public static Dictionary<Vector3I,Chunk> GenerateTerrainForChunks(Dictionary<Vector3I,Chunk> chunks)
	{
		Dictionary<Vector3I,Chunk> newChunks = new();

		foreach ((Vector3I coordinate,Chunk chunk) in chunks)
		{
			for (int x = 0; x < Chunk.SIZE;x++)
			{
				for (int y = 0; y < Chunk.SIZE;y++)
				{
					for (int z = 0; z < Chunk.SIZE;z++)
					{
						Vector3I voxelCoordinate = new Vector3I(x,y,z);
						Vector3I voxelPosition = Chunk.ConvertToVoxelPos(coordinate, voxelCoordinate); 

						int valueY = (int)(_fastNoiseLite.GetNoise2D(voxelPosition.X,voxelPosition.Z) * _amplitude + _offset);

						int depth = valueY - voxelPosition.Y;

						if (depth < 0)
						{
							continue;
						}
						else if(depth == 0)
						{
							chunk.SetVoxel(voxelCoordinate,VoxelTypeEnum.Grass);
						}
						else if(depth <= 5)
						{
							chunk.SetVoxel(voxelCoordinate,VoxelTypeEnum.Dirt);
						}
						else if(depth > 5)
						{
							chunk.SetVoxel(voxelCoordinate,VoxelTypeEnum.Stone);
						}
					}
				}
			}

			newChunks.Add(coordinate,chunk);
		}

		return newChunks;
	}
}
