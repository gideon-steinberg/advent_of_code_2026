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
		DPTable = new Dictionary<string, double>();
		Seen = new HashSet<string>();
		//var val = ProcessPart2(line, "");
		//part1 += val;
		part2input += line;
	}
	part1.Dump();
	
	ProcessPart2(part2input).Dump();
}

public string colours = "roygbv";

public Dictionary<string, double> DPTable = new Dictionary<string, double>();
public HashSet<string> Seen = new HashSet<string>();

// This is way too slow
public double ProcessPart1(string barcode, string currentInstruction)
{
	var DPKey = barcode + ":" + currentInstruction;	
	if (DPTable.ContainsKey(DPKey))
	{
		return DPTable[DPKey];
	}
	if (Seen.Contains(DPKey)) return barcode.Length;
	Seen.Add(DPKey);
	
	if (barcode.Length <= 0) return Int32.MaxValue;
	if (currentInstruction.Length >= barcode.Length)
	{
		DPTable[DPKey] = currentInstruction.Length;
		return currentInstruction.Length;
	}
	
	double minimum = Int32.MaxValue;
	
	if (!IsMatch(barcode,currentInstruction)) 
	{
		DPTable[DPKey] = Int32.MaxValue;
		return Int32.MaxValue;
	}
	
	if (currentInstruction != "")
	{
		var newBarcode = barcode;
		while (IsMatch(newBarcode,currentInstruction))
		{
			if (newBarcode.Trim().Length == 0)
			{
				return currentInstruction.Count();
			}
			newBarcode = newBarcode.Remove(0, Math.Min(currentInstruction.Count(), newBarcode.Count()));
		}
	}
	
	foreach (var c in colours)
	{
		var newInstruction = currentInstruction + c;
		if (IsMatch(barcode, newInstruction))
		{
			minimum = Math.Min(minimum, ProcessPart1(barcode, newInstruction));
		}
	}
	
	DPTable[DPKey] = minimum;
	return minimum;
}

public bool IsMatch(string barcode, string toMatch)
{
	var len = Math.Min(toMatch.Count(), barcode.Count());
	for (var i = 0; i < len; i++)
	{
		if (!(barcode[i] == '?' || barcode[i] == toMatch[i]))
		{
			return false;
		}
	}
	return true;
}

public int ProcessPart2(string barcode)
{
	var i = 0;
	var toProcess = new Queue<string>();
	foreach (var c in colours)
	{
		toProcess.Enqueue(c.ToString());
	}
	
	while (toProcess.Peek() != null)
	{
		var current = toProcess.Dequeue();
		/*if (current == "rrovbrgogryybvro")
		{
			"Got here".Dump();
		}*/
		i++;
		if (i%1000000==0)
		{
			$"{i} : {current}".Dump();
		}
		
		if (!IsMatch(barcode,current))
		{
			continue;
		}
		
		//current.Dump();
		
		var candidate = new StringBuilder(current);
		while (candidate.Length < barcode.Length)
		{
			candidate.Append(current);
		}
		if (IsMatch(barcode,candidate.ToString()))
		{
			current.Dump();
			return current.Count();
		}
		
		foreach (var c in colours)
		{
			toProcess.Enqueue(current + c);
		}
	}
	return 0;
}