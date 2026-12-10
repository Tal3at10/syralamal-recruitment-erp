import React from 'react';
import { useQuery } from '@tanstack/react-query';
import { useParams, useNavigate, Link } from 'react-router-dom';
import { customersApi } from '../api/customers';
import { Layout } from '../components/layout/Layout';
import { Card } from '../components/common/Card';
import { Loading } from '../components/common/Loading';
import { ErrorMessage } from '../components/common/ErrorMessage';

export const CustomerDetails: React.FC = () => {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();

  const { data: customer, isLoading: loadingCustomer } = useQuery({
    queryKey: ['customer', id],
    queryFn: () => customersApi.getById(Number(id)),
  });

  const { data: orders, isLoading: loadingOrders } = useQuery({
    queryKey: ['customer-orders', id],
    queryFn: () => customersApi.getOrders(Number(id)),
  });

  if (loadingCustomer) return <Layout><Loading /></Layout>;
  if (!customer) return <Layout><ErrorMessage message="العميل غير موجود" /></Layout>;

  return (
    <Layout>
      <div className="customer-details-page">
        <div className="page-header">
          <h1 className="page-title">تفاصيل العميل</h1>
          <button onClick={() => navigate('/customers')} className="btn btn-outline">
            العودة للعملاء
          </button>
        </div>

        <Card title="معلومات العميل">
          <div className="info-grid">
            <div className="info-item">
              <span className="info-label">الاسم:</span>
              <span className="info-value">{customer.name}</span>
            </div>
            <div className="info-item">
              <span className="info-label">رقم الجوال:</span>
              <span className="info-value">{customer.mobile}</span>
            </div>
            <div className="info-item">
              <span className="info-label">المدينة:</span>
              <span className="info-value">{customer.city}</span>
            </div>
            <div className="info-item">
              <span className="info-label">تاريخ التسجيل:</span>
              <span className="info-value">
                {new Date(customer.registeredAt).toLocaleDateString('ar-EG')}
              </span>
            </div>
          </div>
        </Card>

        <Card title="طلبات العميل">
          {loadingOrders ? (
            <Loading />
          ) : orders?.length === 0 ? (
            <p className="text-center text-muted">لا توجد طلبات لهذا العميل</p>
          ) : (
            <div className="table-container">
              <table className="data-table">
                <thead>
                  <tr>
                    <th>رقم الطلب</th>
                    <th>الجنسية</th>
                    <th>المهنة</th>
                    <th>الحالة</th>
                    <th>الإجراءات</th>
                  </tr>
                </thead>
                <tbody>
                  {orders?.map((order) => (
                    <tr key={order.id}>
                      <td><strong>{order.orderNumber}</strong></td>
                      <td>{order.nationality}</td>
                      <td>{order.occupation}</td>
                      <td>
                        <span className={`status-badge status-${order.status}`}>
                          {order.statusText}
                        </span>
                      </td>
                      <td>
                        <Link to={`/orders/${order.id}`} className="btn btn-sm btn-outline">
                          التفاصيل
                        </Link>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}
        </Card>
      </div>
    </Layout>
  );
};
