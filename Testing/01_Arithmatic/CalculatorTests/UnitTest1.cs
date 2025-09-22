using Calculator_DLL_Project;

namespace CalculatorTests;

public class Tests
{
    [SetUp]
    public void Setup()
    {
    }
 
    [Test]
    public void Test_AddMethod()
    {
        //AAA
       
        //Arrange
        Calculator obj = new Calculator();
        int actual;
        int expected = 5;
       
        // Act
         actual = obj.Add(2,3);
         
         //Assert
        Assert.AreEqual(expected, actual);
       
    }
    [Test]
    public void Test_SubMethod()
    {
        //AAA
       
        //Arrange
        Calculator obj = new Calculator();
        int actual;
        int expected = 8;
       
        // Act
         actual = obj.Sub(10,2);
         
         //Assert
        Assert.AreEqual(expected, actual);
       
    }
}