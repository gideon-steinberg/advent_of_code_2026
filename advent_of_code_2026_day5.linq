<Query Kind="Program" />

void Main()
{
	var input = @"";
	
	var buttons = input.Split(" ").Select(b => b.Replace("[", "").Replace("]", "")).ToList();
	
	var numbersCanMake = new HashSet<double>();
		
	for (var i = 0; i < buttons.Count(); i++)
	{
		for (var j = 0; j < buttons.Count(); j++)
		{
			for (var k = 0; k < buttons.Count(); k++)
			{
				var a = ResolveButton(buttons[i], 0);
				a = ResolveButton(buttons[j], a);
				a = ResolveButton(buttons[k], a);
				numbersCanMake.Add(a);
			}
		}
	}
	
	numbersCanMake.Sum().Dump();
	
	var queue = new List<double>{0};
	var seen = new HashSet<double>{0};
	
	while (queue.Count() > 0)
	{
		var i = queue[0];
		queue.RemoveAt(0);
		foreach (var button in buttons)
		{
			var a = ResolveButton(button,i);
			if (!seen.Contains(a) && a < 10000)
			{
				seen.Add(a);
				queue.Add(a);
			}
		}
	}
	
	seen.Sum().Dump();
}

public double ResolveButton(string button, double input)
{
	if (button.StartsWith("*"))
	{
		var multi = double.Parse(button.Replace("*", ""));
		return input * multi;
	}
	if (button.StartsWith("/"))
	{
		if (input == 0) return 0;
		var divisor = double.Parse(button.Replace("/", ""));
		return Math.Floor(input / divisor);
	}
	if (button == "oct")
	{
		if (input == 0) return 0;
		var str = "";
		while (input > 7)
		{
			str = input % 8 + str;
			input = Math.Floor(input / 8);
		}
		str = input + str;
		
		return double.Parse(str);
	}
	if (button == "bksp")
	{
		if (input == 0) return 0;
		var str = input.ToString();
		if (str.Length == 1) return 0;
		return double.Parse(str.Substring(0, str.Length - 1));
	}
	if (button.Contains("->"))
	{
		var ops = button.Split("->");
		var str = input.ToString();
		return double.Parse(str.Replace(ops[0],ops[1]));
	}
	if (input == 0) return double.Parse(button);
	return double.Parse(input + button);
}
