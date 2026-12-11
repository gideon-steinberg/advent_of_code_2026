<Query Kind="Program" />

void Main()
{
	var input = @"";

var input2 = @"rgbrgbrgbr
?rv
o??v???y
??bg?v??
??b?????
???";

var input3 = @"rro??
?g
?g???
??r?????
??g?
??
yy?v?o
???v
b?g??
?y??v?or
????r?o
??
?????
?r??v?r";

	var lines = input.Split(Environment.NewLine);
	
	double part1 = 0;
	
	var part2input = "";
	
	foreach (var line in lines)
	{
		var val = Process(line);
		part1 += val;
		part2input += line;
	}
	part1.Dump();
	
	Process(part2input).Dump();
}

public string colours = "roygbv";

public int Process(string input)
{
	
	for (var i = 1; i <= input.Count(); i++)
	{
		// fancy new way of splitting the string into strings of a fixed size
		var inputs = input.Chunk(i).Select(x => new string(x)).ToList();

		var isValid = true;
		for (var j = 0; j <= inputs[0].Length;j++)
		{
			var chars = new HashSet<char>();
			foreach (var cs in inputs)
			{
				if (cs.Count() > j)
				{
					chars.Add(cs[j]);
				}
			}
			
			chars.Remove('?');
			
			if (chars.Count > 1)
			{
				isValid = false;
			}
		}
		
		
		if (isValid)
		{
			return i;
		}
	}
	
	$"failed to find for {input}".Dump();
	return -1;
}
