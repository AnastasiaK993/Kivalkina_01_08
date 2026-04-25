using Bloc1C;
namespace TestProject1
{
    public class UnitTest1
    {
        [Fact]
        public void sred_vel ()
        {
            double sred = 100;
            int count = 10;
            
            Assert.Equal(10,Class2.sred_vel( sred,10) );
        }

        public void vivod ()
        {
            Class2 lolk = new Class2("fit", 1, 1, 1);
            Assert.Equal($"рост1,возраст1,вес тела1,Q1261,7,P,Qp2161,7", lolk.vivod());
        }
    }
}