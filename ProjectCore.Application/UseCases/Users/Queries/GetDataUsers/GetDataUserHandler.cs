using Trello.Application.Dtos.Users;
using Trello.Application.Common.Models;
using Trello.Application.Interfaces;
using Trello.Application.Mappings;
using Trello.Domain.Interfaces.UserRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trello.Application.UseCases.Users.Queries.GetDataUsers
{
    public class GetDataUserHandler
    {
        private readonly IUserRepository _userRepository;
        private readonly IUnitOfWork _unitOfWork;
        public GetDataUserHandler(IUserRepository userRepository, IUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<PagedResult<UserDto>> Handle(UserSearch search, CancellationToken cancellationToken)
        {
            // Chỉ lấy danh sách user và số lượng user từ repository, page và pageSize vẫn giữ nguyên
            var (users, count) = await _userRepository.GetDataAsync(search, cancellationToken);
            var userDtos = users.Select(user => UserMapper.ToDto(user)).ToList();
            return new PagedResult<UserDto>(userDtos, count, search.Page, search.PageSize);
        }


    }
}
