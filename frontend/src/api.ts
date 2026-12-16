import axios from 'axios';
export const api = axios.create({baseURL:'http://localhost:5080/api'}); api.interceptors.request.use(c=>{const t=localStorage.getItem('praxisflow-token'); if(t)c.headers.Authorization=`Bearer ${t}`; return c;});
export type Patient={id:string;firstName:string;lastName:string;birthDate:string;email:string;phone:string}; export type Appointment={id:string;patientId:string;patientName:string;doctorName:string;startsAtUtc:string;endsAtUtc:string;reason:string;status:string};
