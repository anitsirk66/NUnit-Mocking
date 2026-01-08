namespace Rrereshavane
{
    using Skeleton_shit;
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]  //correct
        public void WeaponLoseDurabilityPointsAfterEveryAttack()
        {
            Axe axe = new Axe(40,40); 
            Dummy dummy = new Dummy(90, 60);
            axe.Attack(dummy);
            Assert.AreEqual(39, axe.DurabilityPoints);
        } 
        [Test]  //needs check
        public void IsDamagedWeapon()
        {
            Axe axe = new Axe(30, 2); 
            Dummy dummy = new Dummy(90, 60);

            axe.Attack(dummy);
            axe.Attack(dummy);

            Assert.Throws<InvalidOperationException>(() => axe.Attack(dummy), "Axe is broken.");
        }
        [Test]  //correct
        public void DummyLoseHealthWhenAttacked()
        {
            Dummy dummy = new Dummy(90, 60);
            dummy.TakeAttack(50);
            Assert.AreEqual(40, dummy.Health);
        }
        [Test]  //needs check
        public void DeadDummyException()
        {
            Dummy dummy = new Dummy(90, 60);
            dummy.TakeAttack(90);
            Assert.Throws<InvalidOperationException>(() => dummy.TakeAttack(90), "Dummy is dead.");
        }
        [Test]
        public void DeadDummyGivesXP()  //edited after
        {
            Dummy dummy = new Dummy(90, 60);
            dummy.TakeAttack(90);
            
            Assert.AreEqual(90, dummy.GiveExperience());
        }
        [Test]
        public void AliveDummyNoXP()  //edited after
        {
            Dummy dummy = new Dummy(90, 60);
            
            var result = Assert.Throws<InvalidOperationException>(() => dummy.TakeAttack(25));
            Assert.AreEqual(result.Message, "Target is not dead.");
        }
    }
}