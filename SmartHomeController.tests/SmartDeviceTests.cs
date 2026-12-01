namespace SmartHomeController.tests
{
    public class SmartDeviceTests
    {
        [Fact]
        public void ConstructorSetsIDAndStatus()
        {
            // arrange & act
            SmartDevice device = new SmartDevice(7, "Hall Lamp", true);

            // assert
            Assert.Equal(7, device.DeviceID);
            Assert.Equal("Hall Lamp", device.DeviceName);
            Assert.True(device.Status);
        }

        [Fact]
        public void TurnOn_TurnOff_SetStatusToTrue()
        {
            // arrange
            SmartDevice device = new SmartDevice(1, "Lamp", false);

            // act
            device.TurnOn();

            // assert
            Assert.True(device.Status);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]

        public void TurnOn_FromEitherState_EndsOn(bool startsOn)
        {
            // arrange
            SmartDevice device = new SmartDevice(1, "Lamp", startsOn);

            // act
            device.TurnOn();

            // assert
            Assert.True(device.Status);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(int.MinValue)]

        public void Constructor_IDBelowMinValue_Throw(int id)
        {
            Assert.Throws<ArgumentException>(() => new SmartDevice(id, "Lamp", false));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(30)]
        [InlineData(int.MaxValue)]
        public void Constructor_NameLengthOutOfRange_Throw(int length)
        {
            // arrange & act
            string name = new string('a', length);

            // assert
            Assert.Throws<ArgumentException>(() => new SmartDevice(1, name, true));
        }
    }
}
