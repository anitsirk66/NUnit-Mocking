using Skeleton_shit;

namespace AxeTests
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void DoesWeaponLoseDurabilityPointsAfterEveryAttack()
        {
            Axe axe = new Axe(40, 50);
            Dummy target = new Dummy(90, 20);
            
            axe.Attack(target);

            Assert.AreEqual(49, axe.DurabilityPoints, "Axe durability doesn't change");  
        }
        [Test]
        public void AttackWithDamagedWeapon()
        {
            Axe axe = new Axe(2,2);
            Dummy target = new Dummy(90, 20);

            axe.Attack(target);
            axe.Attack(target);
            //вече е счупена

            var result = Assert.Throws<InvalidOperationException>(()
                => axe.Attack(target));

            Assert.That(result.Message, Is.EqualTo("Axe is broken."));
        }
    }
}