using System;
using System.Collections.Generic;
using System.Text;

namespace FinCore.CustomerService.Tests.Services
{
    public class CustomerServiceTests
    {
        [Fact]
        public void SampleTest_ShouldPass()
        {
            // Arrange
            int expected = 5;
            int actual = 5;
            // Act & Assert
            if (expected != actual)
            {
                throw new Exception($"Test failed: expected {expected}, but got {actual}.");
            }
        }
    }
}
