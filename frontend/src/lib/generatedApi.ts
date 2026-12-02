import { baseApi as api } from "./baseApi";
const injectedRtkApi = api.injectEndpoints({
  endpoints: (build) => ({
    getHealth: build.query<GetHealthApiResponse, GetHealthApiArg>({
      query: () => ({ url: `/api/health` }),
    }),
    devLogin: build.mutation<DevLoginApiResponse, DevLoginApiArg>({
      query: (queryArg) => ({
        url: `/api/dev/login`,
        method: "POST",
        body: queryArg.devLoginRequest,
      }),
    }),
    getMe: build.query<GetMeApiResponse, GetMeApiArg>({
      query: () => ({ url: `/api/me` }),
    }),
    changeLocale: build.mutation<ChangeLocaleApiResponse, ChangeLocaleApiArg>({
      query: (queryArg) => ({
        url: `/api/me/locale`,
        method: "PATCH",
        body: queryArg.localeRequest,
      }),
    }),
    listOrganizations: build.query<
      ListOrganizationsApiResponse,
      ListOrganizationsApiArg
    >({
      query: () => ({ url: `/api/organizations` }),
    }),
    getOrganization: build.query<
      GetOrganizationApiResponse,
      GetOrganizationApiArg
    >({
      query: (queryArg) => ({ url: `/api/organizations/${queryArg.id}` }),
    }),
    listObjects: build.query<ListObjectsApiResponse, ListObjectsApiArg>({
      query: () => ({ url: `/api/objects` }),
    }),
    createObject: build.mutation<CreateObjectApiResponse, CreateObjectApiArg>({
      query: (queryArg) => ({
        url: `/api/objects`,
        method: "POST",
        body: queryArg.createObjectRequest,
      }),
    }),
    getObject: build.query<GetObjectApiResponse, GetObjectApiArg>({
      query: (queryArg) => ({ url: `/api/objects/${queryArg.id}` }),
    }),
    listOrganizationObjects: build.query<
      ListOrganizationObjectsApiResponse,
      ListOrganizationObjectsApiArg
    >({
      query: (queryArg) => ({
        url: `/api/organizations/${queryArg.id}/objects`,
      }),
    }),
    getQuestionnaire: build.query<
      GetQuestionnaireApiResponse,
      GetQuestionnaireApiArg
    >({
      query: (queryArg) => ({
        url: `/api/catalog/questionnaires/${queryArg.code}`,
      }),
    }),
    getBaseValues: build.query<GetBaseValuesApiResponse, GetBaseValuesApiArg>({
      query: () => ({ url: `/api/catalog/base-values` }),
    }),
    getObjectAssessment: build.query<
      GetObjectAssessmentApiResponse,
      GetObjectAssessmentApiArg
    >({
      query: (queryArg) => ({ url: `/api/objects/${queryArg.id}/assessment` }),
    }),
    submitQuestionnaire: build.mutation<
      SubmitQuestionnaireApiResponse,
      SubmitQuestionnaireApiArg
    >({
      query: (queryArg) => ({
        url: `/api/objects/${queryArg.id}/submissions`,
        method: "POST",
        body: queryArg.submissionRequest,
      }),
    }),
    getServiceTypes: build.query<
      GetServiceTypesApiResponse,
      GetServiceTypesApiArg
    >({
      query: () => ({ url: `/api/catalog/service-types` }),
    }),
    getRoadMapStepCatalog: build.query<
      GetRoadMapStepCatalogApiResponse,
      GetRoadMapStepCatalogApiArg
    >({
      query: () => ({ url: `/api/catalog/roadmap-steps` }),
    }),
    getPendingServiceCounts: build.query<
      GetPendingServiceCountsApiResponse,
      GetPendingServiceCountsApiArg
    >({
      query: () => ({ url: `/api/services/pending` }),
    }),
    listObjectServices: build.query<
      ListObjectServicesApiResponse,
      ListObjectServicesApiArg
    >({
      query: (queryArg) => ({
        url: `/api/objects/${queryArg.objectId}/services`,
      }),
    }),
    orderService: build.mutation<OrderServiceApiResponse, OrderServiceApiArg>({
      query: (queryArg) => ({
        url: `/api/objects/${queryArg.objectId}/services`,
        method: "POST",
        body: queryArg.orderServiceRequest,
      }),
    }),
    getService: build.query<GetServiceApiResponse, GetServiceApiArg>({
      query: (queryArg) => ({ url: `/api/services/${queryArg.id}` }),
    }),
    sendServiceToCustomer: build.mutation<
      SendServiceToCustomerApiResponse,
      SendServiceToCustomerApiArg
    >({
      query: (queryArg) => ({
        url: `/api/services/${queryArg.id}/send-to-customer`,
        method: "POST",
        body: queryArg.transitionRequest,
      }),
    }),
    approveService: build.mutation<
      ApproveServiceApiResponse,
      ApproveServiceApiArg
    >({
      query: (queryArg) => ({
        url: `/api/services/${queryArg.id}/approve`,
        method: "POST",
        body: queryArg.transitionRequest,
      }),
    }),
    returnService: build.mutation<
      ReturnServiceApiResponse,
      ReturnServiceApiArg
    >({
      query: (queryArg) => ({
        url: `/api/services/${queryArg.id}/return`,
        method: "POST",
        body: queryArg.transitionRequest,
      }),
    }),
    rejectService: build.mutation<
      RejectServiceApiResponse,
      RejectServiceApiArg
    >({
      query: (queryArg) => ({
        url: `/api/services/${queryArg.id}/reject`,
        method: "POST",
        body: queryArg.transitionRequest,
      }),
    }),
    addServiceComment: build.mutation<
      AddServiceCommentApiResponse,
      AddServiceCommentApiArg
    >({
      query: (queryArg) => ({
        url: `/api/services/${queryArg.id}/comments`,
        method: "POST",
        body: queryArg.addCommentRequest,
      }),
    }),
    setServiceBudget: build.mutation<
      SetServiceBudgetApiResponse,
      SetServiceBudgetApiArg
    >({
      query: (queryArg) => ({
        url: `/api/services/${queryArg.id}/budget`,
        method: "PUT",
        body: queryArg.setBudgetRequest,
      }),
    }),
    addServiceStep: build.mutation<
      AddServiceStepApiResponse,
      AddServiceStepApiArg
    >({
      query: (queryArg) => ({
        url: `/api/services/${queryArg.id}/steps`,
        method: "POST",
        body: queryArg.addStepRequest,
      }),
    }),
    reorderServiceSteps: build.mutation<
      ReorderServiceStepsApiResponse,
      ReorderServiceStepsApiArg
    >({
      query: (queryArg) => ({
        url: `/api/services/${queryArg.id}/steps/order`,
        method: "PUT",
        body: queryArg.reorderStepsRequest,
      }),
    }),
    updateServiceStep: build.mutation<
      UpdateServiceStepApiResponse,
      UpdateServiceStepApiArg
    >({
      query: (queryArg) => ({
        url: `/api/services/${queryArg.id}/steps/${queryArg.stepId}`,
        method: "PUT",
        body: queryArg.updateStepRequest,
      }),
    }),
    deleteServiceStep: build.mutation<
      DeleteServiceStepApiResponse,
      DeleteServiceStepApiArg
    >({
      query: (queryArg) => ({
        url: `/api/services/${queryArg.id}/steps/${queryArg.stepId}`,
        method: "DELETE",
      }),
    }),
    uploadServiceAttachment: build.mutation<
      UploadServiceAttachmentApiResponse,
      UploadServiceAttachmentApiArg
    >({
      query: (queryArg) => ({
        url: `/api/services/${queryArg.id}/attachments`,
        method: "POST",
        body: queryArg.uploadAttachmentRequest,
      }),
    }),
    downloadServiceAttachment: build.query<
      DownloadServiceAttachmentApiResponse,
      DownloadServiceAttachmentApiArg
    >({
      query: (queryArg) => ({
        url: `/api/services/${queryArg.id}/attachments/${queryArg.attachmentId}/download`,
      }),
    }),
    deleteServiceAttachment: build.mutation<
      DeleteServiceAttachmentApiResponse,
      DeleteServiceAttachmentApiArg
    >({
      query: (queryArg) => ({
        url: `/api/services/${queryArg.id}/attachments/${queryArg.attachmentId}`,
        method: "DELETE",
      }),
    }),
  }),
  overrideExisting: false,
});
export { injectedRtkApi as portalApi };
export type GetHealthApiResponse = unknown;
export type GetHealthApiArg = void;
export type DevLoginApiResponse = /** status 200 OK */ LoginResponse;
export type DevLoginApiArg = {
  devLoginRequest: DevLoginRequest;
};
export type GetMeApiResponse = /** status 200 OK */ MeResponse;
export type GetMeApiArg = void;
export type ChangeLocaleApiResponse = /** status 200 OK */ MeResponse;
export type ChangeLocaleApiArg = {
  localeRequest: LocaleRequest;
};
export type ListOrganizationsApiResponse =
  /** status 200 OK */ OrganizationResponse[];
export type ListOrganizationsApiArg = void;
export type GetOrganizationApiResponse =
  /** status 200 OK */ OrganizationResponse;
export type GetOrganizationApiArg = {
  id: string;
};
export type ListObjectsApiResponse =
  /** status 200 OK */ ProtectedObjectResponse[];
export type ListObjectsApiArg = void;
export type CreateObjectApiResponse =
  /** status 201 Created */ ProtectedObjectResponse;
export type CreateObjectApiArg = {
  createObjectRequest: CreateObjectRequest;
};
export type GetObjectApiResponse = /** status 200 OK */ ProtectedObjectResponse;
export type GetObjectApiArg = {
  id: string;
};
export type ListOrganizationObjectsApiResponse =
  /** status 200 OK */ ProtectedObjectResponse[];
export type ListOrganizationObjectsApiArg = {
  id: string;
};
export type GetQuestionnaireApiResponse =
  /** status 200 OK */ QuestionnaireDefinition;
export type GetQuestionnaireApiArg = {
  code: string;
};
export type GetBaseValuesApiResponse =
  /** status 200 OK */ BaseValueDefinition[];
export type GetBaseValuesApiArg = void;
export type GetObjectAssessmentApiResponse =
  /** status 200 OK */ AssessmentResponse;
export type GetObjectAssessmentApiArg = {
  id: string;
};
export type SubmitQuestionnaireApiResponse =
  /** status 200 OK */ AssessmentResponse;
export type SubmitQuestionnaireApiArg = {
  id: string;
  submissionRequest: SubmissionRequest;
};
export type GetServiceTypesApiResponse =
  /** status 200 OK */ ServiceTypeDefinition[];
export type GetServiceTypesApiArg = void;
export type GetRoadMapStepCatalogApiResponse =
  /** status 200 OK */ RoadMapStepDefinition[];
export type GetRoadMapStepCatalogApiArg = void;
export type GetPendingServiceCountsApiResponse =
  /** status 200 OK */ PendingCountResponse[];
export type GetPendingServiceCountsApiArg = void;
export type ListObjectServicesApiResponse =
  /** status 200 OK */ ServiceSummaryResponse[];
export type ListObjectServicesApiArg = {
  objectId: string;
};
export type OrderServiceApiResponse =
  /** status 201 Created */ ServiceSummaryResponse;
export type OrderServiceApiArg = {
  objectId: string;
  orderServiceRequest: OrderServiceRequest;
};
export type GetServiceApiResponse = /** status 200 OK */ ServiceDetailResponse;
export type GetServiceApiArg = {
  id: string;
};
export type SendServiceToCustomerApiResponse =
  /** status 200 OK */ ServiceDetailResponse;
export type SendServiceToCustomerApiArg = {
  id: string;
  transitionRequest: TransitionRequest;
};
export type ApproveServiceApiResponse =
  /** status 200 OK */ ServiceDetailResponse;
export type ApproveServiceApiArg = {
  id: string;
  transitionRequest: TransitionRequest;
};
export type ReturnServiceApiResponse =
  /** status 200 OK */ ServiceDetailResponse;
export type ReturnServiceApiArg = {
  id: string;
  transitionRequest: TransitionRequest;
};
export type RejectServiceApiResponse =
  /** status 200 OK */ ServiceDetailResponse;
export type RejectServiceApiArg = {
  id: string;
  transitionRequest: TransitionRequest;
};
export type AddServiceCommentApiResponse =
  /** status 200 OK */ ServiceCommentResponse;
export type AddServiceCommentApiArg = {
  id: string;
  addCommentRequest: AddCommentRequest;
};
export type SetServiceBudgetApiResponse =
  /** status 200 OK */ ServiceDetailResponse;
export type SetServiceBudgetApiArg = {
  id: string;
  setBudgetRequest: SetBudgetRequest;
};
export type AddServiceStepApiResponse =
  /** status 200 OK */ ServiceDetailResponse;
export type AddServiceStepApiArg = {
  id: string;
  addStepRequest: AddStepRequest;
};
export type ReorderServiceStepsApiResponse =
  /** status 200 OK */ ServiceDetailResponse;
export type ReorderServiceStepsApiArg = {
  id: string;
  reorderStepsRequest: ReorderStepsRequest;
};
export type UpdateServiceStepApiResponse =
  /** status 200 OK */ ServiceDetailResponse;
export type UpdateServiceStepApiArg = {
  id: string;
  stepId: string;
  updateStepRequest: UpdateStepRequest;
};
export type DeleteServiceStepApiResponse =
  /** status 200 OK */ ServiceDetailResponse;
export type DeleteServiceStepApiArg = {
  id: string;
  stepId: string;
};
export type UploadServiceAttachmentApiResponse =
  /** status 200 OK */ ServiceAttachmentResponse;
export type UploadServiceAttachmentApiArg = {
  id: string;
  uploadAttachmentRequest: UploadAttachmentRequest;
};
export type DownloadServiceAttachmentApiResponse =
  /** status 200 OK */ DownloadAttachmentResponse;
export type DownloadServiceAttachmentApiArg = {
  id: string;
  attachmentId: string;
};
export type DeleteServiceAttachmentApiResponse = unknown;
export type DeleteServiceAttachmentApiArg = {
  id: string;
  attachmentId: string;
};
export type LoginResponse = {
  token: string;
};
export type DevLoginRequest = {
  userKey: string;
};
export type MeResponse = {
  id: string;
  organizationId: null | string;
  fullName: string;
  email: string;
  role: string;
  preferredLocale: string;
};
export type LocaleRequest = {
  locale: string;
};
export type OrganizationResponse = {
  id: string;
  name: string;
  inn: null | string;
  region: null | string;
  createdAt: string;
};
export type ProtectedObjectResponse = {
  id: string;
  organizationId: string;
  name: string;
  kind: string;
  description: null | string;
  createdAt: string;
  score: null | number | string;
};
export type CreateObjectRequest = {
  name: string;
  kind: string;
  description: null | string;
};
export type QuestionType =
  "SingleChoice" | "MultipleChoice" | "Text" | "Number";
export type OptionDefinition = {
  code: string;
  text: {
    [key: string]: string;
  };
  value: number | string;
};
export type QuestionDefinition = {
  code: string;
  text: {
    [key: string]: string;
  };
  type: QuestionType;
  isRequired: boolean;
  baseValueCode?: null | string;
  options: OptionDefinition[];
};
export type QuestionnaireDefinition = {
  code: string;
  title: {
    [key: string]: string;
  };
  questions: QuestionDefinition[];
};
export type BaseValueUnit = "Percent" | "Boolean" | "Count";
export type BaseValueDefinition = {
  code: string;
  name: {
    [key: string]: string;
  };
  unit: BaseValueUnit;
  weight: number | string;
};
export type JsonElement = any;
export type AnswerResponse = {
  questionCode: string;
  value: JsonElement;
};
export type BaseValueResponse = {
  baseValueCode: string;
  value: number | string;
};
export type AssessmentResponse = {
  questionnaireCode: null | string;
  submittedAt: null | string;
  answers: AnswerResponse[];
  baseValues: BaseValueResponse[];
  score: null | number | string;
};
export type AnswerRequest = {
  questionCode: string;
  value: JsonElement;
};
export type SubmissionRequest = {
  questionnaireCode: string;
  answers: AnswerRequest[];
};
export type ServiceTypeDefinition = {
  type: string;
  title: {
    [key: string]: string;
  };
  description: {
    [key: string]: string;
  };
  hasSteps: boolean;
  hasReport: boolean;
  hasLinks: boolean;
  hasImplementationTable: boolean;
  hasBudget: boolean;
  isAvailable: boolean;
};
export type RoadMapStepDefinition = {
  code: string;
  title: {
    [key: string]: string;
  };
  description: {
    [key: string]: string;
  };
  measureType: string;
  estimatedCost: number | string;
};
export type PendingCountResponse = {
  objectId: string;
  count: number | string;
};
export type ServiceSummaryResponse = {
  id: string;
  protectedObjectId: string;
  type: string;
  status: string;
  budgetLimit: null | number | string;
  createdAt: string;
  updatedAt: string;
};
export type OrderServiceRequest = {
  type: string;
};
export type ServiceStepResponse = {
  id: string;
  stepCode: string;
  title: {
    [key: string]: string;
  };
  description: {
    [key: string]: string;
  };
  measureType: string;
  estimatedCost: number | string;
  order: number | string;
  dependsOnStepId: null | string;
};
export type ServiceAttachmentResponse = {
  id: string;
  fileName: string;
  contentType: string;
  sizeBytes: number | string;
  uploadedAt: string;
};
export type ServiceCommentResponse = {
  id: string;
  stepId: null | string;
  stepTitleSnapshot: null | string;
  authorUserId: string;
  text: string;
  createdAt: string;
};
export type ServiceDetailResponse = {
  id: string;
  protectedObjectId: string;
  type: string;
  status: string;
  budgetLimit: null | number | string;
  totalCost: number | string;
  createdAt: string;
  updatedAt: string;
  steps: ServiceStepResponse[];
  attachments: ServiceAttachmentResponse[];
  comments: ServiceCommentResponse[];
};
export type TransitionRequest = {
  comment: null | string;
};
export type AddCommentRequest = {
  stepId: null | string;
  text: string;
};
export type SetBudgetRequest = {
  budgetLimit: null | number | string;
};
export type AddStepRequest = {
  stepCode: string;
};
export type ReorderStepsRequest = {
  stepIds: string[];
};
export type UpdateStepRequest = {
  estimatedCost: number | string;
  dependsOnStepId: null | string;
};
export type UploadAttachmentRequest = {
  fileName: string;
  base64Content: string;
};
export type DownloadAttachmentResponse = {
  fileName: string;
  contentType: string;
  base64Content: string;
};
export const {
  useGetHealthQuery,
  useDevLoginMutation,
  useGetMeQuery,
  useChangeLocaleMutation,
  useListOrganizationsQuery,
  useGetOrganizationQuery,
  useListObjectsQuery,
  useCreateObjectMutation,
  useGetObjectQuery,
  useListOrganizationObjectsQuery,
  useGetQuestionnaireQuery,
  useGetBaseValuesQuery,
  useGetObjectAssessmentQuery,
  useSubmitQuestionnaireMutation,
  useGetServiceTypesQuery,
  useGetRoadMapStepCatalogQuery,
  useGetPendingServiceCountsQuery,
  useListObjectServicesQuery,
  useOrderServiceMutation,
  useGetServiceQuery,
  useSendServiceToCustomerMutation,
  useApproveServiceMutation,
  useReturnServiceMutation,
  useRejectServiceMutation,
  useAddServiceCommentMutation,
  useSetServiceBudgetMutation,
  useAddServiceStepMutation,
  useReorderServiceStepsMutation,
  useUpdateServiceStepMutation,
  useDeleteServiceStepMutation,
  useUploadServiceAttachmentMutation,
  useDownloadServiceAttachmentQuery,
  useDeleteServiceAttachmentMutation,
} = injectedRtkApi;
