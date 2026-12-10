import React from 'react';
import { useQuery } from '@tanstack/react-query';
import { Link } from 'react-router-dom';
import { ordersApi } from '../api/orders';
import { Layout } from '../components/layout/Layout';
import { Card } from '../components/common/Card';
import { Loading } from '../components/common/Loading';
import { ErrorMessage } from '../components/common/ErrorMessage';
import { useAuth } from '../context/AuthContext';

const statusColors: Record<number, string> = {
  1: 'status-new',
  2: 'status-contracted',
  3: 'status-cv',
  4: 'status-office',
  5: 'status-processing',
  6: 'status-flight',
  7: 'status-arrived',
  8: 'status-completed',
};

export const OrdersList: React.FC = () => {
  const { user } = useAuth();
  const { data: orders, isLoading, error } = useQuery({
    queryKey: ['orders'],
    queryFn: ordersApi.getAll,
  });

  if (isLoading) return <Layout><Loading /></Layout>;
  if (error) return <Layout><ErrorMessage message="فشل في تحميل الطلبات" /></Layout>;

  return (
    <Layout>
      <div className="orders-page">
        <div className="page-header">
          <h1 className="page-title">الطلبات</h1>
          {(user?.role === 'Admin' || user?.role === 'Sales') && (
            <Link to="/orders/create" className="btn btn-primary">
              إضافة طلب جديد
            </Link>
          )}
        </div>

        <Card>
          <div className="table-container">
            <table className="data-table">
              <thead>
                <tr>
                  <th>رقم الطلب</th>
                  <th>العميل</th>
                  <th>الجنسية</th>
                  <th>المهنة</th>
                  <th>الموظف المسؤول</th>
                  <th>المكتب الخارجي</th>
                  <th>الحالة</th>
                  <th>تاريخ الإنشاء</th>
                  <th>الإجراءات</th>
                </tr>
              </thead>
              <tbody>
                {orders?.length === 0 ? (
                  <tr>
                    <td colSpan={9} className="text-center">لا توجد طلبات</td>
                  </tr>
                ) : (
                  orders?.map((order) => (
                    <tr key={order.id}>
                      <td><strong>{order.orderNumber}</strong></td>
                      <td>{order.customerName}</td>
                      <td>{order.nationality}</td>
                      <td>{order.occupation}</td>
                      <td>{order.assignedUserName}</td>
                      <td>{order.foreignOfficeName || '-'}</td>
                      <td>
                        <span className={`status-badge ${statusColors[order.status]}`}>
                          {order.statusText}
                        </span>
                      </td>
                      <td>{new Date(order.createdAt).toLocaleDateString('ar-EG')}</td>
                      <td>
                        <Link to={`/orders/${order.id}`} className="btn btn-sm btn-outline">
                          التفاصيل
                        </Link>
                      </td>
                    </tr>
                  ))
                )}
              </tbody>
            </table>
          </div>
        </Card>
      </div>
    </Layout>
  );
};
