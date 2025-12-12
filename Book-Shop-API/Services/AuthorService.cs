using Book_Shop_API.DTOs.Requests;
using Book_Shop_API.DTOs.Responses;
using Book_Shop_API.Models;
using Book_Shop_API.Repositories.IRepositories;
using Book_Shop_API.Services.IServices;
using Mapster;

namespace Book_Shop_API.Services
{
    public class AuthorService : IAuthorService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AuthorService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<AuthorResponse> CreateAuthorAsync(AuthorCreateRequest request)
        {
            var author = request.Adapt<Author>();
            await _unitOfWork.Repository<Author>().CreateAsync(author);
            await _unitOfWork.SaveAsync();
            return author.Adapt<AuthorResponse>();
        }

        public async Task<AuthorResponse> UpdateAuthorAsync(AuthorUpdateRequest request)
        {
            var author = await _unitOfWork.Repository<Author>().GetAsync(u => u.Id == request.Id);
            if (author == null) throw new KeyNotFoundException("Author not found");

            request.Adapt(author);
            // Assuming tracked entity updates on save
            // Just to be sure with GenericRepo pattern if tracking defaults. 
            // GenericRepo does GetAll as NoTracking usually but GetAsync(tracked: false) default. 
            // We need to fetch tracked for update or just map and call Update if available.
            // Generic Repository Create/Remove are there. Update is missing in standard IGenericRepository.
            // But EF Core tracks changes if retrieved from context. 

            // Re-fetch tracked for update safety if GetAsync defaults to NoTracking (which it does in my implementation).
            // Correction: I should update Update logic to fetch tracked.

            var authorTracked = await _unitOfWork.Repository<Author>().GetAsync(u => u.Id == request.Id, tracked: true);
            if (authorTracked == null) throw new KeyNotFoundException("Author not found");

            request.Adapt(authorTracked);
            await _unitOfWork.SaveAsync();

            return authorTracked.Adapt<AuthorResponse>();
        }

        public async Task DeleteAuthorAsync(int id)
        {
            var author = await _unitOfWork.Repository<Author>().GetAsync(u => u.Id == id);
            if (author != null)
            {
                await _unitOfWork.Repository<Author>().RemoveAsync(author);
                await _unitOfWork.SaveAsync();
            }
        }

        public async Task<IEnumerable<AuthorResponse>> GetAllAuthorsAsync()
        {
            var authors = await _unitOfWork.Repository<Author>().GetAllAsync();
            return authors.Adapt<IEnumerable<AuthorResponse>>();
        }

        public async Task<AuthorResponse?> GetAuthorByIdAsync(int id)
        {
            var author = await _unitOfWork.Repository<Author>().GetAsync(u => u.Id == id);
            return author?.Adapt<AuthorResponse>();
        }
    }
}
