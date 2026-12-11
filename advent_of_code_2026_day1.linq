<Query Kind="Program" />

void Main()
{
	var input = @"";

	var nums = input.Split(Environment.NewLine).Select(int.Parse);
	
	var countNums = new Dictionary<int,int>();
	foreach (var num in nums)
	{
		if (!countNums.ContainsKey(num))
		{
			countNums[num] = 0;
		}
		countNums[num]++;
	}
	
	var part1 = 1;
    foreach (var val in countNums.OrderBy(kv =>-kv.Value).Take(3))
	{
		part1 *= val.Key;
	}
	
	part1.Dump();
	
	var part2 = 1;
    foreach (var val in countNums.OrderBy(kv =>kv.Value).Take(3))
	{
		part2 *= val.Key;
	}
	
	part2.Dump();
}
