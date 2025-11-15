import { Component, OnInit } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { UserService } from '../../../../core/services/user.service';
import { User } from '../../../../core/models/user.model';
import { CreateUserDialogComponent } from '../create-user-dialog/create-user-dialog.component';

@Component({
  selector: 'app-user-list',
  templateUrl: './user-list.component.html',
  styleUrls: ['./user-list.component.scss']
})
export class UserListComponent implements OnInit {
  users: User[] = [];
  displayedColumns: string[] = ['username', 'email', 'firstName', 'lastName', 'roles', 'enabled', 'actions'];

  constructor(
    private userService: UserService,
    private dialog: MatDialog
  ) {}

  ngOnInit(): void {
    this.loadUsers();
  }

  loadUsers(): void {
    this.userService.getAllUsers().subscribe({
      next: (users) => this.users = users,
      error: (error) => console.error('Error loading users:', error)
    });
  }

  openCreateDialog(): void {
    const dialogRef = this.dialog.open(CreateUserDialogComponent, {
      width: '500px'
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result) {
        this.loadUsers();
      }
    });
  }

  toggleUserStatus(userId: string, currentStatus: boolean): void {
    const action = currentStatus ? 'disable' : 'enable';
    this.userService.toggleUserStatus(userId, action).subscribe({
      next: () => this.loadUsers(),
      error: (error) => console.error(`Error ${action}ing user:`, error)
    });
  }

  getRoleColor(role: string): string {
    const roleColors: { [key: string]: string } = {
      'admin': 'role-admin',
      'supervisor': 'role-supervisor',
      'operative': 'role-operative',
      'customer': 'role-customer'
    };
    return roleColors[role] || '';
  }
}
