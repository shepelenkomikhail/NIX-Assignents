namespace MissionControlTests;

using MissionControl;
using Moq;
using Xunit;

public class MissionControlTests
    {
        [Fact]
        public void LaunchShip_SundayNoLaunch_Test()
        {
            //Arrange
            var dateTimeProviderMock = new Mock<IDateTimeProvider>();
            dateTimeProviderMock.Setup(m => m.GetDayOfWeek()).Returns(DayOfWeek.Sunday);

            var shipMock = new Mock<Spaceship>();

            MissionControl missionControl = new MissionControl(dateTimeProviderMock.Object);

            //Act
            string launchMessage = missionControl.LaunchShip(shipMock.Object, default(int), default(string));

            //Assert
            Assert.Equal("We don't work on Sundays", launchMessage);
        }


        [Fact]
        public void LaunchShip_Monday_Launch_Test()
        {
            //Arrange
            var dateTimeProviderMock = new Mock<IDateTimeProvider>();
            dateTimeProviderMock.Setup(m => m.GetDayOfWeek()).Returns(DayOfWeek.Monday);

            var shipMock = new Mock<ILaunchable>();
            shipMock.Setup(m => m.PrepareLaunch(It.IsAny<int>(), It.IsAny<string>())).Returns(true);
            shipMock.Setup(m => m.Name).Returns("Solaris Explorer");

            MissionControl missionControl = new MissionControl(dateTimeProviderMock.Object);

            //Act
            string launchMessage = missionControl.LaunchShip(shipMock.Object, default(int), default(string));

            //Assert
            Assert.Equal("Launching Solaris Explorer", launchMessage);
        }

        [Fact]
        public void ShipMaintanence_Test()
        {
            //Arrange
            var dateTimeProviderMock = new Mock<IDateTimeProvider>();

            var shipMock = new Mock<Spaceship>();
            shipMock.Setup(m => m.PerformSystemCheck()).Returns(true);

            MissionControl missionControl = new MissionControl(dateTimeProviderMock.Object);

            //Act
            missionControl.ShipMaintanence(shipMock.Object);

            //Assert
            Assert.Single(missionControl.MaintainedShips);
        }

        //Todo: create additional tests for the LaunchShip method 
        
        [Fact]
        public void LaunchShip_PrepareLaunchReturnsFalse_ReturnsNotReadyMessage()
        {
            // Arrange
            var dateTimeProviderMock = new Mock<IDateTimeProvider>();
            dateTimeProviderMock.Setup(m => m.GetDayOfWeek()).Returns(DayOfWeek.Tuesday);

            var shipMock = new Mock<ILaunchable>();
            shipMock.Setup(m => m.PrepareLaunch(It.IsAny<int>(), It.IsAny<string>())).Returns(false);

            var missionControl = new MissionControl(dateTimeProviderMock.Object);

            // Act
            var result = missionControl.LaunchShip(shipMock.Object, default, default);

            // Assert
            Assert.Equal("Ship is not in a state to be launched", result);
        }

        [Fact]
        public void LaunchShip_PrepareLaunchReturnsTrue_ReturnsLaunchingMessage()
        {
            // Arrange
            var dateTimeProviderMock = new Mock<IDateTimeProvider>();
            dateTimeProviderMock.Setup(m => m.GetDayOfWeek()).Returns(DayOfWeek.Wednesday);

            var shipMock = new Mock<ILaunchable>();
            shipMock.Setup(m => m.PrepareLaunch(It.IsAny<int>(), It.IsAny<string>())).Returns(true);
            shipMock.Setup(m => m.Name).Returns("TestShip");

            var missionControl = new MissionControl(dateTimeProviderMock.Object);

            // Act
            var result = missionControl.LaunchShip(shipMock.Object, default, default);

            // Assert
            Assert.Equal("Launching TestShip", result);
        }
        
        [Fact]
        public void LaunchShip_CallsPrepareLaunch_ExactlyOnce()
        {
            // Arrange
            var dateTimeProviderMock = new Mock<IDateTimeProvider>();
            dateTimeProviderMock.Setup(m => m.GetDayOfWeek()).Returns(DayOfWeek.Tuesday);

            var shipMock = new Mock<ILaunchable>();
            shipMock.Setup(m => m.PrepareLaunch(It.IsAny<int>(), It.IsAny<string>())).Returns(true);
            shipMock.Setup(m => m.Name).Returns("TestShip");

            var missionControl = new MissionControl(dateTimeProviderMock.Object);

            // Act
            missionControl.LaunchShip(shipMock.Object, default, default);

            // Assert
            shipMock.Verify(m => m.PrepareLaunch(It.IsAny<int>(), It.IsAny<string>()), Times.Once);
        }
        
        [Fact]
        public void ShipMaintanence_PerformSystemCheckFalse_DoesNotAddShip()
        {
            // Arrange
            var dateTimeProviderMock = new Mock<IDateTimeProvider>();

            var shipMock = new Mock<Spaceship>();
            shipMock.Setup(m => m.PerformSystemCheck()).Returns(false);

            MissionControl missionControl = new MissionControl(dateTimeProviderMock.Object);

            // Act
            missionControl.ShipMaintanence(shipMock.Object);

            // Assert
            Assert.Empty(missionControl.MaintainedShips);
        }
    }
