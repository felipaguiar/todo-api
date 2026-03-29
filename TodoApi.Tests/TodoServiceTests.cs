using Moq;
using TodoApi.Domain.Interface;
using TodoApi.Domain.Entities;
using TodoApi.Domain.Enums;
using TodoApi.Application.Service;

namespace TodoApi.TodoApi.Tests
{
    public class TodoServiceTests
    {
        [Fact]
        public async Task Add_Should_Call_Reepository_And_SaveChanges()
        {
            // Arrange
            var repositoryMock = new Mock<ITodoRepository>();
            var unitOfWorkMock = new Mock<IUnitOfWork>();

            var service = new TodoService(repositoryMock.Object, unitOfWorkMock.Object);

            var todoItem = new TodoItem
            {
                Title = "Test Todo",
                Description = "Test Description",
                ExpirationDate = DateOnly.FromDateTime(DateTime.Now),
                Status = TodoStatus.Concluido
            };
            // Act
            await service.Add(todoItem);
            // Assert
            repositoryMock.Verify(r => r.Add(todoItem), Times.Once);
            unitOfWorkMock.Verify(r => r.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task Delete_Should_Call_Repository_And_SaveChanges_When_Successful()
        {
            // Arrange
            var repositoryMock = new Mock<ITodoRepository>();
            var unitOfWorkMock = new Mock<IUnitOfWork>();
            repositoryMock.Setup(r => r.Delete(1)).ReturnsAsync(true);
            var service = new TodoService(repositoryMock.Object, unitOfWorkMock.Object);
            // Act
            var result = await service.Delete(1);
            // Assert
            Assert.True(result);
            repositoryMock.Verify(r => r.Delete(1), Times.Once);
            unitOfWorkMock.Verify(r => r.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task Delete_Should_Call_Repository_But_Not_SaveChanges_When_Failed()
        {
            // Arrange
            var repositoryMock = new Mock<ITodoRepository>();
            var unitOfWorkMock = new Mock<IUnitOfWork>();

            repositoryMock.Setup(r => r.Delete(1)).ReturnsAsync(false);

            var service = new TodoService(repositoryMock.Object, unitOfWorkMock.Object);
            // Act
            var result = await service.Delete(1);
            // Assert
            Assert.False(result);
            repositoryMock.Verify(r => r.Delete(1), Times.Once);
            unitOfWorkMock.Verify(r => r.SaveChangesAsync(), Times.Never);
        }

        [Fact]
        public async Task GetAllTodo_Should_Call_Repository()
        {
            // Arrange
            var repositoryMock = new Mock<ITodoRepository>();
            var unitOfWorkMock = new Mock<IUnitOfWork>();
            var service = new TodoService(repositoryMock.Object, unitOfWorkMock.Object);

            var items = new List<TodoItem>
            {
                new TodoItem { Id = 1, Title = "Test Todo 1", Description = "Test Description 1", ExpirationDate = DateOnly.FromDateTime(DateTime.Now), Status = TodoStatus.Concluido },
                new TodoItem { Id = 2, Title = "Test Todo 2", Description = "Test Description 2", ExpirationDate = DateOnly.FromDateTime(DateTime.Now), Status = TodoStatus.Pendente }
            };

            repositoryMock.Setup(r => r.GetAllTodo()).ReturnsAsync(items);
            // Act
            var result = await service.GetAllTodo();
            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
            repositoryMock.Verify(r => r.GetAllTodo(), Times.Once);
        }

        [Fact]
        public async Task GetById_Should_Return_Item_When_Found()
        {
            //Arrange
            var repositoryMock = new Mock<ITodoRepository>();
            var unitOfWorkMock = new Mock<IUnitOfWork>();

            var todoItem = new TodoItem
            {
                Id = 1,
                Title = "Test Todo",
                Description = "Test Description",
                ExpirationDate = DateOnly.FromDateTime(DateTime.Now),
                Status = TodoStatus.Concluido
            };

            repositoryMock.Setup(r => r.GetById(1)).ReturnsAsync(todoItem);

            var service = new TodoService(repositoryMock.Object, unitOfWorkMock.Object);

            //Act
            var result = await service.GetById(1);

            //Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("Test Todo", result.Title);
            repositoryMock.Verify(r => r.GetById(1), Times.Once);
        }

        [Fact]
        public async Task GetById_Should_Return_Null_When_Not_Found()
        {
            //Arrange
            var repositoryMock = new Mock<ITodoRepository>();
            var unitOfWorkMock = new Mock<IUnitOfWork>();

            repositoryMock.Setup(r => r.GetById(1)).ReturnsAsync((TodoItem?)null);

            var service = new TodoService(repositoryMock.Object, unitOfWorkMock.Object);
            //Act
            var result = await service.GetById(1);
            //Assert
            Assert.Null(result);
            repositoryMock.Verify(r => r.GetById(1), Times.Once);
        }

        [Fact]
        public async Task Update_Should_Call_Repository_And_SaveChanges()
        {
            // Arrange
            var repositoryMock = new Mock<ITodoRepository>();
            var unitOfWorkMock = new Mock<IUnitOfWork>();

            var service = new TodoService(repositoryMock.Object, unitOfWorkMock.Object);

            var todoItem = new TodoItem
            {
                Id = 1,
                Title = "Updated Todo",
                Description = "Updated Description",
                ExpirationDate = DateOnly.FromDateTime(DateTime.Now),
                Status = TodoStatus.Pendente
            };
            // Act
            await service.Update(todoItem);
            // Assert
            repositoryMock.Verify(r => r.Update(todoItem), Times.Once);
            unitOfWorkMock.Verify(r => r.SaveChangesAsync(), Times.Once);
        }
        [Fact]
        public async Task GetByStatusAndExpirationDate_Should_Return_Item_When_Found()
        {
            // Arrange
            var repositoryMock = new Mock<ITodoRepository>();
            var unitOfWorkMock = new Mock<IUnitOfWork>();

            var todoItem = new TodoItem
            {
                Id = 1,
                Title = "Test Todo",
                Description = "Test Description",
                ExpirationDate = DateOnly.FromDateTime(DateTime.Now),
                Status = TodoStatus.Concluido
            };
            repositoryMock.Setup(r => r.GetByStatusAndExpirationDate(TodoStatus.Concluido, It.IsAny<DateOnly>())).ReturnsAsync(todoItem);
            var service = new TodoService(repositoryMock.Object, unitOfWorkMock.Object);

            // Act
            var result = await service.GetByStatusAndExpirationDate(TodoStatus.Concluido, DateOnly.FromDateTime(DateTime.Now));
            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("Test Todo", result.Title);
            repositoryMock.Verify(r => r.GetByStatusAndExpirationDate(TodoStatus.Concluido, It.IsAny<DateOnly>()), Times.Once);
        }
    }
}
