using System;
namespace ConsoleApp1.Planets
{
	public abstract class Planet
	{
		string Name { get; set; }

		public virtual void Orbit()
		{
			throw new NotImplementedException();
		}
	}
}

