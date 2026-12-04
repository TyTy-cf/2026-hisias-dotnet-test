using HesiasTest.Entities;
using HesiasTest.Services;
using Microsoft.AspNetCore.Mvc;

namespace HesiasTest.Controllers;

[Route("api/genres")]
public class GenresController(INamedEntityService<Genre> service) : NamedEntityController<Genre>(service);

[Route("api/platforms")]
public class PlatformsController(INamedEntityService<Platform> service) : NamedEntityController<Platform>(service);

[Route("api/publishers")]
public class PublishersController(INamedEntityService<Publisher> service) : NamedEntityController<Publisher>(service);

[Route("api/classifications")]
public class ClassificationsController(INamedEntityService<Classification> service) : NamedEntityController<Classification>(service);

[Route("api/business-models")]
public class BusinessModelsController(INamedEntityService<BusinessModel> service) : NamedEntityController<BusinessModel>(service);
