import { Mapper } from '../../../../core/base/utils/mapper';
import {
  CreateApplicationRequest,
  CreatePermissionRequest,
  CreateServiceRequest,
  UpdateApplicationRequest,
} from '../../../../core/domain/requests/applications';
import {
  CreateApplicationRestRequest,
  CreatePermissionRestRequest,
  CreateServiceRestRequest,
  UpdateApplicationRestRequest,
} from './applications-rest.entity';

export class CreatePermissionRestRequestMapper
  implements Mapper<CreatePermissionRequest, CreatePermissionRestRequest>
{
  map(param: CreatePermissionRequest): CreatePermissionRestRequest {
    return {
      name: param.name,
      value: param.value,
      apiEndpoint: param.apiEndpoint,
      httpVerb: param.httpVerb,
    };
  }
}

export class CreateServiceRestRequestMapper
  implements Mapper<CreateServiceRequest, CreateServiceRestRequest>
{
  private readonly permissionMapper = new CreatePermissionRestRequestMapper();

  map(param: CreateServiceRequest): CreateServiceRestRequest {
    return {
      title: param.title,
      permissions: param.permissions.map(permission =>
        this.permissionMapper.map(permission)
      ),
    };
  }
}

export class CreateApplicationRestRequestMapper
  implements Mapper<CreateApplicationRequest, CreateApplicationRestRequest>
{
  private readonly serviceMapper = new CreateServiceRestRequestMapper();

  map(param: CreateApplicationRequest): CreateApplicationRestRequest {
    return {
      title: param.title,
      services: param.services.map(service =>
        this.serviceMapper.map(service)
      ),
    };
  }
}

export class UpdateApplicationRestRequestMapper
  implements Mapper<UpdateApplicationRequest, UpdateApplicationRestRequest>
{
  private readonly serviceMapper = new CreateServiceRestRequestMapper();

  map(param: UpdateApplicationRequest): UpdateApplicationRestRequest {
    return {
      id: param.id,
      title: param.title,
      services: param.services.map(service =>
        this.serviceMapper.map(service)
      ),
    };
  }
}
