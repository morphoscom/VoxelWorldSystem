using Godot;
using System;
using System.Drawing;

public partial class Chunk
{
	public const byte SIZE = 16; 
	private Voxel[] _voxels = new Voxel[SIZE * SIZE * SIZE]; 
}
