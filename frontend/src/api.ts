import axios from 'axios';
export const api = axios.create({baseURL:'http://localhost:5080/api'}); api.interceptors.request.use(c=>{const t=localStorage.getItem('praxisflow-token'); if(t)c.headers.Authorization=`Bearer ${t}`; return c;});
export type Patient={id:string;firstName:string;lastName:string;birthDate:string;email:string;phone:string}; export type Appointment={id:string;patientId:string;patientName:string;doctorName:string;startsAtUtc:string;endsAtUtc:string;reason:string;status:string};
export type ConversationSummary={id:string;createdAtUtc:string;updatedAtUtc:string;archivedAtUtc?:string|null;preview:string}
export type ConversationMessage={sequence:number;role:string;content?:string|null;createdAtUtc:string}
export type WorkflowToolExecution={sequence:number;toolCallId:string;toolName:string;argumentsJson:string;resultJson?:string|null;status:string;error?:string|null;durationMs?:number|null;createdAtUtc:string}
export type WorkflowExecution={id:string;requestId:string;userMessage:string;assistantResponse?:string|null;status:string;error?:string|null;startedAtUtc:string;completedAtUtc?:string|null;durationMs?:number|null;toolExecutions:WorkflowToolExecution[]}
export type ConversationDetail={conversation:ConversationSummary;messages:ConversationMessage[];workflows:WorkflowExecution[]}
export type Integration={id:string;name:string;providerType:string;enabled:boolean;status:string;lastConnectionTestUtc?:string|null;lastSuccessfulSyncUtc?:string|null;lastError?:string|null;configurationKeys:string[]}
export type IntegrationExecution={id:string;operation:string;status:string;error?:string|null;detail?:string|null;startedAtUtc:string;completedAtUtc?:string|null;durationMs?:number|null}
export type IntegrationDetail={integration:Integration;executions:IntegrationExecution[]}
