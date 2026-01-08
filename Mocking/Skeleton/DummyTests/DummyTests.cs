using Skeleton;
using System.Diagnostics.Contracts;
namespace DummyTests
{
    public class DummyTests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void Constructor_Test()
        {
            Dummy dummy = new Dummy(40, 10);
            Assert.That(dummy.Health, Is.EqualTo(40));
            Assert.That(dummy.experience, Is.EqualTo(10));
        }
        [Test]
        public void IsDead_Returns_NullHealth()
        {
            Dummy dummy = new Dummy(40, 20);
            var result = dummy.IsDead();
            Assert.AreEqual(true, result);
        }
        [Test]
        public void DoesDummyLoseHealthWhenAttacked()
        {
            Dummy dummy = new Dummy(20, 40);
            dummy.TakeAttack(16);

            Assert.AreEqual(4, dummy.Health, "Dummy lost health.");
        }
        [Test]
        public void DeadDummyException()
        {
            Dummy dummy = new Dummy(20, 40);

            dummy.TakeAttack(16);
            dummy.TakeAttack(2);
            dummy.TakeAttack(2);

            var result = Assert.Throws<InvalidOperationException>(()
                => dummy.TakeAttack(20));
            Assert.That(result.Message, Is.EqualTo("Dummy is dead."));
        }

        [Test]
        public void DeadDummyGivesXP()
        {
            Dummy dummy = new Dummy(20, 20);
            dummy.TakeAttack(20);

            Assert.That(() => dummy.GiveExperience(), Is.EqualTo(20));
        }
        [Test]
        public void AliveDummyDoesNotGiveXP()
        {
            Dummy dummy = new Dummy(40, 20);
            var res = Assert.Throws<InvalidOperationException>(() => dummy.TakeAttack(20));

            Assert.That(res.Message, Is.EqualTo("Target is not dead."));
        }
    }
}