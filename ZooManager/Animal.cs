using System;

namespace Zoo_Manager
{
    internal abstract class Animal
    {
        public abstract string Feed();
        public abstract string Move();
        public abstract string Vocalize();
        public abstract string Swim();
        public abstract string Climb();
        public abstract string fly();
    }

    internal class Lion : Animal
    {
        public override string Climb()
        {
            throw new NotImplementedException();
        }

        public override string Feed() => "The lion eats meat.";

        public override string fly()
        {
            throw new NotImplementedException();
        }

        public override string Move() => "The lion prowls its territory.";

        public override string Swim() => "The Lion hates water";

        public override string Vocalize() => "Roar!";
    }

    internal class Snake : Animal
    {
        public override string Climb() => "The snake climb a tree to catch his prey";

        public override string Feed() => "The snake swallows a mouse whole.";

        public override string fly()
        {
            throw new NotImplementedException();
        }

        public override string Move() => "The snake slithers silently.";

        public override string Swim()
        {
            throw new NotImplementedException();
        }

        public override string Vocalize() => "Hiss!";
    }

    internal class Turtle : Animal
    {
        public override string Climb()
        {
            throw new NotImplementedException();
        }

        public override string Feed() => "The turtle munches on lettuce.";

        public override string fly()
        {
            throw new NotImplementedException();
        }

        public override string Move() => "The turtle crawls slowly.";

        public override string Swim() => "The turtle swims fast in water";

        public override string Vocalize() => "...";
    }

    internal class Wolf : Animal
    {
        public override string Climb()
        {
            throw new NotImplementedException();
        }

        public override string Feed() => "The wolf devours its prey.";

        public override string fly()
        {
            throw new NotImplementedException();
        }

        public override string Move() => "The wolf runs swiftly across the forest.";

        public override string Swim()
        {
            throw new NotImplementedException();
        }

        public override string Vocalize() => "Howl!";
    }

    internal class Bird : Animal
    {
        public override string Climb()
        {
            throw new NotImplementedException();
        }

        public override string Feed() => "The bird pecks at seeds.";

        public override string fly() => "The bird shours through its habitat";


        public override string Move() => "The bird jumps from branch to branch.";

        public override string Swim()
        {
            throw new NotImplementedException();
        }

        public override string Vocalize() => "Chirp!";
    }

    internal class Elephant : Animal
    {
        public override string Climb()
        {
            throw new NotImplementedException();
        }

        public override string Feed() => "The elephant grabs leaves with its trunk.";

        public override string fly()
        {
            throw new NotImplementedException();
        }

        public override string Move() => "The elephant walks heavily.";

        public override string Swim()
        {
            throw new NotImplementedException();
        }

        public override string Vocalize() => "Trumpet!";
    }
}

