namespace Zoo_Manager
{
    internal static class AnimalFactory
    {
        public static Animal CreateAnimal(string animalType)
        {
            switch (animalType.ToLower())
            {
                case "lion": return new Lion();
                case "snake": return new Snake();
                case "turtle": return new Turtle();
                case "wolf": return new Wolf();
                case "bird": return new Bird();
                case "elephant": return new Elephant();
                default:
                    throw new ArgumentException("Unknown animal type", nameof(animalType));
            }
        }
    }
}


