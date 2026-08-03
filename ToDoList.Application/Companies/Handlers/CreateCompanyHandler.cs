using AutoMapper;
using MediatR;
using ToDoList.Application.Companies.Commands;
using ToDoList.Application.Companies.DTOs;
using ToDoList.Domain.Entities;
using ToDoList.Domain.Interfaces.Repositories;
using ToDoList.Domain.Services;

namespace ToDoList.Application.Companies.Handlers
{
    public class CreateCompanyHandler : IRequestHandler<CreateCompanyCommand, CompanyDTO>
    {
        private readonly IRepository<Company> _companyRepository;
        private readonly IMapper _mapper;
        private readonly IApiKeyService _apiKeyService;
        public CreateCompanyHandler(IMapper mapper, IRepository<Company> companyRepository, IApiKeyService apiKeyService)
        {
            _companyRepository = companyRepository;
            _mapper = mapper;
            _apiKeyService = apiKeyService;

        }
        public async Task<CompanyDTO> Handle(CreateCompanyCommand request, CancellationToken cancellationToken)
        {
            var company = _mapper.Map<Company>(request);

            var apiKey = _apiKeyService.Generate();

            var apiKeyEntity = new ApiKey
            {
                KeyHash = _apiKeyService.Hash(apiKey),
                Company = company,
                IsActive = true,
                CreatedAt = DateTime.Now,
            };

            company.ApiKeys.Add(apiKeyEntity);

            var createdCompany = await _companyRepository
                .AddAsync(company);

            var response = _mapper.Map<CompanyDTO>(createdCompany);

            response.ApiKey = apiKey;

            return response;
        }
    }
}
