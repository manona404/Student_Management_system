namespace Demo
{
    internal class Person
    {
		private int id;

		private string name= default!;


        public string Name
		{
			get { return name; }
			set { name = value; }
		}

		public int Id
		{
			get { return id; }
			set { id = value; }
		}
        public Person(int id, string name)
        {
            this.id = id;
            this.name = name;
        }
		
	}
}
