using DAL.Entities;
using DAL.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace BLL.Service
{
    public class MockTestService
    {

            private readonly MockTestRepository _repo;

            public MockTestService()
            {
                _repo = new MockTestRepository();
            }

            public async Task<IEnumerable<MockTest>> GetAllAsync()
            {
                return await _repo.GetAllAsync() ?? [];
            }

            public async Task<IEnumerable<MockTest>> SearchAsync(string key)
            {
                return await _repo.SearchAsync(key) ?? [];
            }

            public async Task DeleteAsync(int id)
            {
                await _repo.DeleteAsync(id);
            }

            public async Task AddAsync(string? testTile, string? skillArea, string? startTime, string? endTime,
                string? candidateId, string? score)
            {
                if (string.IsNullOrEmpty(testTile) || string.IsNullOrEmpty(skillArea) ||
                    string.IsNullOrEmpty(startTime) || string.IsNullOrEmpty(endTime) ||
                    string.IsNullOrEmpty(candidateId) || string.IsNullOrEmpty(score))
                {
                    throw new ArgumentException("All fields are required.");
                }

                if (!float.TryParse(score, out var parsedScore))
                    throw new ArgumentException("Invalid score format.");

                if (!TimeOnly.TryParse(startTime, out var parsedStartTime))
                    throw new ArgumentException("Invalid start time format.");

                if (!TimeOnly.TryParse(endTime, out var parsedEndTime))
                    throw new ArgumentException("Invalid end time format.");

                if (parsedStartTime > parsedEndTime)
                {
                    throw new ArgumentException("end time must be earlier than start time");
                }

                if (!int.TryParse(candidateId, out var parsedCandidateId))
                    throw new ArgumentException("Invalid candidate ID format.");

                if (!IsValidString(testTile))
                {
                    throw new ArgumentException("Invalid test title format.");
                }
                if (parsedScore > 180 || parsedScore < 0)
                {
                    throw new ArgumentException("Score must be >= 0 and <= 180");
                }
            var mockTests = await _repo.GetAllAsync();

                var MockTest = new MockTest
                {
                    TestId = mockTests.Any() ? mockTests.Max(mt => mt.TestId) + 1 : 1,
                    TestTitle = testTile,
                    SkillArea = skillArea,
                    StartTime = parsedStartTime,
                    EndTime = parsedEndTime,
                    CandidateId = parsedCandidateId,
                    Score = parsedScore,
                };

                 await _repo.AddAsync(MockTest);
        }

            public async Task UpdateAsync(string id, string? testTile, string? skillArea, string? startTime, string? endTime,
                string? candidateId, string? score)
            {
            if (string.IsNullOrEmpty(testTile) || string.IsNullOrEmpty(skillArea) ||
                string.IsNullOrEmpty(startTime) || string.IsNullOrEmpty(endTime) ||
                string.IsNullOrEmpty(candidateId) || string.IsNullOrEmpty(score))
            {
                throw new ArgumentException("All fields are required.");
            }

            if (!float.TryParse(score, out var parsedScore))
                throw new ArgumentException("Invalid score format.");

            if (!TimeOnly.TryParse(startTime, out var parsedStartTime))
                throw new ArgumentException("Invalid start time format.");

            if (!TimeOnly.TryParse(endTime, out var parsedEndTime))
                throw new ArgumentException("Invalid end time format.");

            if (parsedStartTime > parsedEndTime)
            {
                throw new ArgumentException("start time must be earlier than end time");
            }

            if (!int.TryParse(candidateId, out var parsedCandidateId))
                throw new ArgumentException("Invalid candidate ID format.");

            if (!int.TryParse(id, out var parsedId))
                throw new ArgumentException("Invalid ID format.");

            if (!IsValidString(testTile))
            {
                throw new ArgumentException("Invalid test title format.");
            }
            if(parsedScore > 180 || parsedScore < 0)
            {
                throw new ArgumentException("Score must be >= 0 and <= 180");
            }

            var MockTest = new MockTest
            {
                TestId = parsedId,
                TestTitle = testTile,
                SkillArea = skillArea,
                StartTime = parsedStartTime,
                EndTime = parsedEndTime,
                CandidateId = parsedCandidateId,
                Score = parsedScore,
            };
            await _repo.UpdateAsync(MockTest);
        }

            private bool IsValidString(string _string)
            {
                if (string.IsNullOrWhiteSpace(_string))
                    return false;

                if (_string.Length < 5 || _string.Length > 150)
                    return false;

                if (!Regex.IsMatch(_string, @"^[A-Za-z0-9\s]+$"))
                    return false;

                string[] words = _string.Split(" ", StringSplitOptions.RemoveEmptyEntries);

                foreach (var word in words)
                {
                    char first = word[0];
                    if (!char.IsUpper(first) && (first < '1' || first > '9'))
                        return false;
                }

                return true;
            }
        }
}
