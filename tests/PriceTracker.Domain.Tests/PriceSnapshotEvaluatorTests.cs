namespace PriceTracker.Domain.Tests
{
    public class PriceSnapshotEvaluatorTests
    {
        [Fact]
        public void Evaluate_PromotionWithoutDeclaredLowestPrice_ReturnsSuspicious()
        {
            // Arrange
            var snapshot = new PriceSnapshot
            {
                IsOnPromotion = true,
                DeclaredLowestPrice = null
            };
            var evaluator = new PriceSnapshotEvaluator();

            // Act
            var result = evaluator.Evaluate(new[] { snapshot });

            // Assert
            Assert.Equal(Verdict.Suspicious, result);
        }

        [Fact]
        public void Evaluate_EmptyHistory_ReturnsInsufficientData()
        {
            // Arrange
            var snapshot = Array.Empty<PriceSnapshot>();
            var evaluator = new PriceSnapshotEvaluator();

            // Act
            var result = evaluator.Evaluate(snapshot);

            // Assert
            Assert.Equal(Verdict.InsufficientData, result);

        }

        [Fact]
        public void Evaluate_DeclaredLowestPriceGreaterThanPrice_ReturnsSuspicious()
        {
            // Arrange
            var snapshot = new PriceSnapshot
            {
                Price = 100,
                DeclaredLowestPrice = 150
            };
            var evaluator = new PriceSnapshotEvaluator();

            // Act
            var result = evaluator.Evaluate(new[] { snapshot });

            // Assert
            Assert.Equal(Verdict.Suspicious, result);
        }

        [Fact]
        public void Evaluate_DeclaredLowestPriceGreaterThanPriceForMoreSnapshots_ReturnsSuspicious()
        {
            // Arrange
            var snapshot1 = new PriceSnapshot
            {
                Price = 70
            };
            var snapshot2 = new PriceSnapshot
            {
                Price = 100,
                DeclaredLowestPrice = 90
            };
            var evaluator = new PriceSnapshotEvaluator();

            // Act
            var result = evaluator.Evaluate(new[] { snapshot1, snapshot2 });

            // Assert
            Assert.Equal(Verdict.Suspicious, result);
        }

        [Fact]
        public void Evaluate_CurrentPriceLowerThanLastPrice_ReturnsFair()
        {
            //Arrange
            var snapshot1 = new PriceSnapshot
            {
                Price = 70
            };
            var snapshot2 = new PriceSnapshot
            {
                Price = 50,
                IsOnPromotion = true,
                DeclaredLowestPrice = 50
            };
            var evaluator = new PriceSnapshotEvaluator();

            //Act
            var result = evaluator.Evaluate(new[] { snapshot1, snapshot2 });

            // Assert
            Assert.Equal(Verdict.Fair, result);
        }

        [Fact]
        public void Evaluate_CurrentPriceEqualToLastPriceOnPromotion_ReturnsSuspicious()
        {
            // Arrange
            var snapshot1 = new PriceSnapshot
            {
                Price = 100,
            };
            var snapshot2 = new PriceSnapshot
            {
                Price = 100,
                DeclaredLowestPrice = 100,
                IsOnPromotion = true
            };
            var evaluator = new PriceSnapshotEvaluator();

            // Act
            var result = evaluator.Evaluate(new[] { snapshot1, snapshot2 });

            // Assert
            Assert.Equal(Verdict.Suspicious, result);
        }

        [Fact]
        public void Evaluate_OneSnapshotOnTheListWithoutPromotion_ReturnsInsufficientData()
        {
            // Arrange
            var snapshot = new PriceSnapshot
            {
                Price = 100,
                IsOnPromotion = false
            };
            var evaluator = new PriceSnapshotEvaluator();

            // Act
            var result = evaluator.Evaluate(new[] { snapshot });

            // Assert
            Assert.Equal(Verdict.InsufficientData, result);
        }

        [Fact]
        public void Evaluate_GrowingPriceWithoutPromotion_ReturnsFair()
        {
            // Arrange
            var snapshot1 = new PriceSnapshot
            {
                Price = 70,
                IsOnPromotion = false
            };
            var snapshot2 = new PriceSnapshot
            {
                Price = 80,
                IsOnPromotion = false
            };
            var snapshot3 = new PriceSnapshot
            {
                Price = 90,
                IsOnPromotion = false
            };
            var evaluator = new PriceSnapshotEvaluator();

            // Act
            var result = evaluator.Evaluate(new[] { snapshot1, snapshot2, snapshot3 });

            // Assert
            Assert.Equal(Verdict.Fair, result);
        }

        [Fact]
        public void Evaluate_MinimumPriceBeforePromotionEqualToDeclaredLowestPrice_ReturnsFair()
        {
            // Arrange
            var snapshot1 = new PriceSnapshot
            {
                Price = 100,
                IsOnPromotion = false
            };
            var snapshot2 = new PriceSnapshot
            {
                Price = 80,
                IsOnPromotion = true,
                DeclaredLowestPrice = 100
            };
            var evaluator = new PriceSnapshotEvaluator();

            // Act
            var result = evaluator.Evaluate(new[] { snapshot1, snapshot2 });

            // Assert
            Assert.Equal(Verdict.Fair, result);
        }

        [Fact]
        public void Evaluate_NoSnapshotsBeforePromotion_ReturnsInsufficientData()
        {
            // Arrange
            var snapshot1 = new PriceSnapshot
            {
                Price = 80,
                IsOnPromotion = true,
                DeclaredLowestPrice = 100
            };
            var evaluator = new PriceSnapshotEvaluator();

            // Act
            var result = evaluator.Evaluate(new[] { snapshot1 });

            //Assert
            Assert.Equal(Verdict.InsufficientData, result);
        }
    }
}
