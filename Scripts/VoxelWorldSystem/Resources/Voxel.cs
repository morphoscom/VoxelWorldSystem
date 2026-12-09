using Godot;
using System;

public struct Voxel
{
	public VoxelTypeEnum VoxelType;

	public Voxel(VoxelTypeEnum voxelType)
	{
		VoxelType = voxelType;
	}
}
