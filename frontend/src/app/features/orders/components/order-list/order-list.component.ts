import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { MatDialog } from '@angular/material/dialog';
import { OrderService } from '../../../../core/services/order.service';
import { AuthService } from '../../../../core/services/auth.service';
import { Order } from '../../../../core/models/order.model';
import { CreateOrderDialogComponent } from '../create-order-dialog/create-order-dialog.component';

@Component({
  selector: 'app-order-list',
  templateUrl: './order-list.component.html',
  styleUrls: ['./order-list.component.scss']
})
export class OrderListComponent implements OnInit {
  orders: Order[] = [];
  displayedColumns: string[] = ['description', 'createDate', 'dueDate', 'status', 'actions'];
  canChangeStatus = false;
  canAssign = false;

  constructor(
    private orderService: OrderService,
    private authService: AuthService,
    private router: Router,
    private dialog: MatDialog
  ) {}

  ngOnInit(): void {
    this.loadOrders();
    this.canChangeStatus = this.authService.hasAnyRole(['admin', 'supervisor', 'operative']);
    this.canAssign = this.authService.hasAnyRole(['admin', 'supervisor']);
  }

  loadOrders(): void {
    this.orderService.getAllOrders().subscribe({
      next: (orders) => this.orders = orders,
      error: (error) => console.error('Error loading orders:', error)
    });
  }

  openCreateDialog(): void {
    const dialogRef = this.dialog.open(CreateOrderDialogComponent, {
      width: '500px'
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result) {
        this.loadOrders();
      }
    });
  }

  viewOrder(orderId: string): void {
    this.router.navigate(['/orders', orderId]);
  }

  updateStatus(orderId: string, newStatus: string): void {
    this.orderService.updateOrderStatus(orderId, { status: newStatus }).subscribe({
      next: () => this.loadOrders(),
      error: (error) => console.error('Error updating status:', error)
    });
  }
}
