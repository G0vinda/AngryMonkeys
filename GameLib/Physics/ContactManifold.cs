namespace GameLib.Physics;

public struct ContactManifold
{
    public Contact ContactA { get; }
    public Contact ContactB { get; }

    public ContactManifold(Contact contact)
    {
        ContactA = contact;
    }
    
    public ContactManifold(Contact contactA, Contact contactB)
    {
        ContactA = contactA;
        ContactB = contactB;
    }
}