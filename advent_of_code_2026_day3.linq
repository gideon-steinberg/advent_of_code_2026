<Query Kind="Program" />

void Main()
{
	var input = @"";

	var input1 = @"..#..
.....
#...#
.....
..#..";

var input2=@"#######
#######
#######
#######
#######
#######
#######";

var input3 = @"..#..
.....
#...#
.....
..#..";

var input4 = @"....#..
.......
#......
.......
......#
.......
..#....";

var input5 = @"#.###
.##.#
##.##
.#.#.
.##.#";

var input6 = @".#...
....#
.....
#....
...#.";

	var lines = input.Split(Environment.NewLine);
	var width = lines[0].Count();
	var height = lines.Count();
	
	var grid = new bool[height,width];
	
	for (var x = 0; x < width; x++)
	{
		for (var y = 0; y < height; y++)
		{
			grid[y,x] = lines[y][x] == '#';
		}
	}
	
	var part1 = 0;
	var part2 = 0;
	
	for (var x = 0; x < width; x++)
	{
		for (var y = 0; y < height; y++)
		{
			if (!grid[y,x])
			{
				continue;
			}
			
			var maxI = width - x;
			maxI = Math.Max(maxI, height-y);
			for (var i = 1; i <= maxI; i++)
			{
				try {
					if (grid[y+i,x] && grid[y,x+i] && grid[y+i,x+i])
					{
						part1++;
					}
				} catch{}
			}
		}
	}
	// My attempt at getting the maths correct.
	// It doesn't work.
	/*			for (var diff = 1; diff <= maxI + 1; diff++)
				{
					try {
						if (grid[y+i-diff,x+diff] && grid[y+diff,x+i-diff] && grid[y+i+diff,x-diff])
						{
							//if (!(y+i-diff == y+i+diff && x+diff == x-diff))
							part2++;
							$"{i}:{diff}  {y},{x} {y+i-diff},{x+diff} {y+diff},{x+i-diff} {y+i+diff},{x-diff}".Dump();
						}
					    if (grid[y+i+diff,x-diff] && grid[y-diff,x+i+diff] && grid[y+i-diff,x+diff])
						{
							//if (!(y+i-diff == y+i+diff && x+diff == x-diff))
							part2++;
							$"{i}:{diff}  {y},{x} {y+i+diff},{x-diff} {y-diff},{x+i+diff} {y+i-diff},{x+diff}".Dump();
						}
						//$"{i}:{diff}  {y},{x} {y+i-diff},{x+diff} {y+diff},{x+i-diff} {y+i+diff},{x+i-diff}".Dump();
						
						} catch {}
				}
			}
		}
	}*/
	part1.Dump();
	
	// I hate geometry and apparently Gemini understands how the rotations actually work.
	// Do I understand the maths? No.
	// Was I close? Not really.
	for (var dx = 1; dx < width; dx++)
	{
		for (var dy = 0; dy < width - dx; dy++)
		{
			for (var x = dy; x < width - dx;x++)
			{
				for (var y = 0; y < height - dx - dy; y++)
				{
					try {
						if (grid[y,x] && grid[y + dy,x+ dx] && grid[y + dy + dx,x + dx - dy] && grid[y + dx, x - dy])
						{
							part2++;
						}
					} catch {}
				}
			}
		}
	}
	part2.Dump();
}
