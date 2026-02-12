# OOP Basics 3 - Deeper inheritance and other abstractions

Our old model failed to capture many nuances of what we are trying to model. 

So we needed to expand our model to go deeper. 

We extend mammals to include dogs (and other later) with some extended state. 
We extend our bird to eagles (and others later) with some extended state. 

This means that we have three levels to out inheritance heirarchy:
```
        Animal
        /     \
    Mammal    Bird
     /           \ 
   Dog          Eagle
```

While this lets us model more complex relationships - it does become tricky to handle. 

The reason is not so clear from our examples, but what you can notice is that the state and behaviour of the bottom classes (dog, eagle) is split up. 

Some state and behaviour is encapsulated in the Animal class, some in the Mammal and Bird classes, then some in the Dog and Eagle classes. 

It becomes very difficult to extend this further, since you need to keep track of where everything is. 
We also are missing some key aspects of this model - namely the ability to swim or fly. 
Some birds can fly, some can swim, etc. Those would require further splitting of types and deeper inheritance heirarchies. This quickly leads to a great deal of complexity. 

Thankfully there is an abstraction inside C# called an interface that solves this issue. The next branch will look at interfaces and how they provide a contract that lets us emulate multiple inheritance. 