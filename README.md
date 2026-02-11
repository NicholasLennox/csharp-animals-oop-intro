# OOP Basics 2 - Intro to inheritance

One of the core pillars of OOP is inheritance - the ability to share code via a IS-A relationship.

A mammal IS A animal
A bird IS A animal 

Thats how you can think about inheritance. 

You then get shared access to all the non-private members of the parent class, in this case Animal. 

Additionally, we mark Animal as abstract, as it shouldnt have instances created from it (it should be mammals and birds). This also sets the intention of Animal to act as a base class.

We can extend mammal and bird specific state and behaviour in the child classes.

We also can override methods (including implementing abstract methods) which are marked as virtual in the parent class.

While we modelled deeper, it still does not feel enough. We would like to get to different kinds of mammals, differnt kinds of birds. 

Thats the next step, and this introduces a deep inheritance heirarchy. This has its own problems, and we will see how interfaces help solve some of these modelling problems. 
