<Query Kind="Program" />

void Main()
{
	var input = @"";
	var part1 = 0;
	
	var lights = "roygbv";
	
	var currentLight = 'r';
	foreach (var i in input)
	{
		var index = lights.IndexOf(i);
		var currentIndex = lights.IndexOf(currentLight);
		
		if (index == currentIndex)
		{
			part1 += lights.Count();
		}
		else if (index > currentIndex)
		{
			part1 += index - currentIndex;
		}
		else 
		{
			part1 += index + (lights.Count() - currentIndex);
		}
		currentLight = i;
	}
	
	part1.Dump();
	
	var numInstructionsPerInput = new Dictionary<char,int>();
	var part2 = 0;
	foreach (var i in input)
	{
		if (!numInstructionsPerInput.ContainsKey(i))
		{
			numInstructionsPerInput[i] = 0;
		}
		numInstructionsPerInput[i]++;
		part2+=6;
	}
	
	numInstructionsPerInput.Dump();
	part2--; // account for r to v
	part2--; // account for v to b
	part2--; // account for b to g
	part2-=2; // account for g to o	
	// apparently no y in my input :shrug:
	part2.Dump();
}